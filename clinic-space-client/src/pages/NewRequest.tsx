import { FormEvent, useEffect, useMemo, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import './NewRequest.css';

interface Requester {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
}

interface Region {
  regionId: number;
  regionName: string;
}

interface Site {
  siteId: number;
  siteName: string;
}

interface Building {
  buildingId: number;
  buildingName: string;
}

interface Budget {
  id: number;
  firstName: string;
  lastName: string;
  costCode: number;
}

interface RequestForm {
  regionId: string;
  siteId: string;
  buildingId: string;
  budgetId: string;
  startDate: string;
  endDate: string;
  isSinkRequired: boolean | null;
  isClinicalCouchRequired: boolean | null;
  additionalInfo: string;
}

const initialForm: RequestForm = {
  regionId: '',
  siteId: '',
  buildingId: '',
  budgetId: '',
  startDate: '',
  endDate: '',
  isSinkRequired: null,
  isClinicalCouchRequired: null,
  additionalInfo: '',
};

const claimTypes = {
  id: [
    'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier',
    'nameid',
    'sub',
  ],
  firstName: [
    'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname',
    'given_name',
  ],
  lastName: [
    'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname',
    'family_name',
  ],
  email: [
    'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress',
    'email',
  ],
};

function getRequester(accessToken: string): Requester {
  const payload = accessToken.split('.')[1];
  if (!payload) throw new Error('Your sign-in token is invalid. Please sign in again.');

  const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
  const paddedBase64 = base64.padEnd(Math.ceil(base64.length / 4) * 4, '=');
  const binary = window.atob(paddedBase64);
  const bytes = Uint8Array.from(binary, (character) => character.charCodeAt(0));
  const claims = JSON.parse(new TextDecoder().decode(bytes)) as Record<string, unknown>;
  const claim = (types: string[]) => types.map((type) => claims[type]).find(Boolean);
  const id = claim(claimTypes.id);
  const firstName = claim(claimTypes.firstName);
  const lastName = claim(claimTypes.lastName);
  const email = claim(claimTypes.email);

  if (
    typeof id !== 'string' ||
    typeof firstName !== 'string' ||
    typeof lastName !== 'string' ||
    typeof email !== 'string'
  ) {
    throw new Error('Your sign-in token is missing account details. Please sign in again.');
  }

  return { id, firstName, lastName, email };
}

async function getApiError(response: Response): Promise<string> {
  const body: { detail?: string; Detail?: string; title?: string } | null = await response
    .json()
    .catch(() => null);
  return (
    body?.detail ??
    body?.Detail ??
    body?.title ??
    `The request failed (${response.status}). Please try again.`
  );
}

async function getJson<T>(url: string, accessToken: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(url, {
    headers: { Authorization: `Bearer ${accessToken}` },
    signal,
  });
  if (!response.ok) throw new Error(await getApiError(response));
  return response.json() as Promise<T>;
}

function localDateTimeToIso(value: string): string {
  return new Date(value).toISOString();
}

export default function NewRequest() {
  const { session } = useAuth();
  const navigate = useNavigate();
  const [form, setForm] = useState<RequestForm>(initialForm);
  const [regions, setRegions] = useState<Region[]>([]);
  const [sites, setSites] = useState<Site[]>([]);
  const [buildings, setBuildings] = useState<Building[]>([]);
  const [budgets, setBudgets] = useState<Budget[]>([]);
  const [isLoadingLookups, setIsLoadingLookups] = useState(true);
  const [isLoadingSites, setIsLoadingSites] = useState(false);
  const [isLoadingBuildings, setIsLoadingBuildings] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState('');
  const endDateInput = useRef<HTMLInputElement>(null);

  const requester = useMemo(() => {
    if (!session?.accessToken) return null;
    try {
      return getRequester(session.accessToken);
    } catch {
      return null;
    }
  }, [session?.accessToken]);

  useEffect(() => {
    if (!session?.accessToken) {
      setError('Your session has expired. Please sign in again.');
      setIsLoadingLookups(false);
      return undefined;
    }

    const controller = new AbortController();
    setIsLoadingLookups(true);
    Promise.all([
      getJson<Region[]>('/api/v1/location/region', session.accessToken, controller.signal),
      getJson<Budget[]>('/api/v1/budget', session.accessToken, controller.signal),
    ])
      .then(([regionResults, budgetResults]) => {
        setRegions(regionResults);
        setBudgets(budgetResults);
      })
      .catch((lookupError: unknown) => {
        if (!controller.signal.aborted) {
          setError(
            lookupError instanceof Error
              ? lookupError.message
              : 'Unable to load request options. Please try again.'
          );
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setIsLoadingLookups(false);
      });

    return () => controller.abort();
  }, [session?.accessToken]);

  useEffect(() => {
    if (!session?.accessToken || !form.regionId) {
      setSites([]);
      return undefined;
    }

    const controller = new AbortController();
    setIsLoadingSites(true);
    getJson<{ sites: Site[] }>(
      `/api/v1/location/region/${form.regionId}`,
      session.accessToken,
      controller.signal
    )
      .then((region) => setSites(region.sites))
      .catch((lookupError: unknown) => {
        if (!controller.signal.aborted) {
          setError(
            lookupError instanceof Error
              ? lookupError.message
              : 'Unable to load sites. Please try again.'
          );
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setIsLoadingSites(false);
      });

    return () => controller.abort();
  }, [form.regionId, session?.accessToken]);

  useEffect(() => {
    if (!session?.accessToken || !form.siteId) {
      setBuildings([]);
      return undefined;
    }

    const controller = new AbortController();
    setIsLoadingBuildings(true);
    getJson<{ buildings: Building[] }>(
      `/api/v1/location/site/${form.siteId}`,
      session.accessToken,
      controller.signal
    )
      .then((site) => setBuildings(site.buildings))
      .catch((lookupError: unknown) => {
        if (!controller.signal.aborted) {
          setError(
            lookupError instanceof Error
              ? lookupError.message
              : 'Unable to load buildings. Please try again.'
          );
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setIsLoadingBuildings(false);
      });

    return () => controller.abort();
  }, [form.siteId, session?.accessToken]);

  const isDirty = Object.entries(form).some(([key, value]) => value !== initialForm[key as keyof RequestForm]);

  const handleCancel = () => {
    if (isDirty && !window.confirm('Discard this clinical space request? Your changes will be lost.')) {
      return;
    }
    navigate('/dashboard');
  };

  const updateForm = <K extends keyof RequestForm>(key: K, value: RequestForm[K]) => {
    setForm((current) => ({ ...current, [key]: value }));
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError('');

    if (!requester || !session?.accessToken) {
      setError('Your sign-in details are unavailable. Please sign in again.');
      return;
    }

    const invalidEndDate =
      Boolean(form.startDate && form.endDate) &&
      new Date(form.endDate).getTime() <= new Date(form.startDate).getTime();
    endDateInput.current?.setCustomValidity(
      invalidEndDate ? 'End date and time must be after the start date and time.' : ''
    );
    if (!event.currentTarget.reportValidity()) return;

    setIsSubmitting(true);
    try {
      const response = await fetch('/api/v1/space-request', {
        method: 'POST',
        headers: {
          Authorization: `Bearer ${session.accessToken}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          requestedBy: requester.id,
          buildingId: Number(form.buildingId),
          startDate: localDateTimeToIso(form.startDate),
          endDate: localDateTimeToIso(form.endDate),
          budgetId: Number(form.budgetId),
          isSinkRequired: form.isSinkRequired,
          isClinicalCouchRequired: form.isClinicalCouchRequired,
          additionalInfo: form.additionalInfo.trim(),
        }),
      });
      if (!response.ok) throw new Error(await getApiError(response));
      navigate('/dashboard', { replace: true });
    } catch (submitError) {
      setError(
        submitError instanceof Error
          ? submitError.message
          : 'Unable to submit the request. Please try again.'
      );
      setIsSubmitting(false);
    }
  };

  return (
    <div className="new-request-page">
      <header className="dashboard-header">
        <h1>Clinic Space</h1>
        <span>
          {requester ? `${requester.firstName} ${requester.lastName}` : ''}
        </span>
      </header>
      <main className="new-request-content">
        <button className="back-link" type="button" onClick={handleCancel}>
          Back to Dashboard
        </button>
        <section className="new-request-card" aria-labelledby="new-request-heading">
          <h2 id="new-request-heading">New Clinical Space Request</h2>
          <p className="new-request-intro">Complete the form to request a clinical space.</p>

          {error && (
            <div className="new-request-error" role="alert">
              {error}
            </div>
          )}
          {session && !requester && (
            <div className="new-request-error" role="alert">
              Your sign-in token is missing account details. Please sign in again.
            </div>
          )}

          <form onSubmit={handleSubmit}>
            <div className="request-form-grid">
              <div className="request-form-field">
                <span className="request-field-label">Requester Name</span>
                <output>{requester ? `${requester.firstName} ${requester.lastName}` : 'Unavailable'}</output>
              </div>
              <div className="request-form-field">
                <span className="request-field-label">Requester Email ID</span>
                <output>{requester?.email ?? 'Unavailable'}</output>
              </div>

              <div className="request-form-field">
                <label htmlFor="request-region">Region <span aria-hidden="true">*</span></label>
                <select
                  id="request-region"
                  required
                  value={form.regionId}
                  disabled={isLoadingLookups}
                  onChange={(event) => {
                    setError('');
                    setSites([]);
                    setBuildings([]);
                    setForm((current) => ({
                      ...current,
                      regionId: event.target.value,
                      siteId: '',
                      buildingId: '',
                    }));
                  }}
                >
                  <option value="">{isLoadingLookups ? 'Loading regions...' : 'Select a region'}</option>
                  {regions.map((region) => (
                    <option key={region.regionId} value={region.regionId}>{region.regionName}</option>
                  ))}
                </select>
              </div>

              <div className="request-form-field">
                <label htmlFor="request-site">Site <span aria-hidden="true">*</span></label>
                <select
                  id="request-site"
                  required
                  value={form.siteId}
                  disabled={!form.regionId || isLoadingSites}
                  onChange={(event) => {
                    setError('');
                    setBuildings([]);
                    setForm((current) => ({
                      ...current,
                      siteId: event.target.value,
                      buildingId: '',
                    }));
                  }}
                >
                  <option value="">{isLoadingSites ? 'Loading sites...' : 'Select a site'}</option>
                  {sites.map((site) => (
                    <option key={site.siteId} value={site.siteId}>{site.siteName}</option>
                  ))}
                </select>
              </div>

              <div className="request-form-field">
                <label htmlFor="request-building">Building <span aria-hidden="true">*</span></label>
                <select
                  id="request-building"
                  required
                  value={form.buildingId}
                  disabled={!form.siteId || isLoadingBuildings}
                  onChange={(event) => updateForm('buildingId', event.target.value)}
                >
                  <option value="">{isLoadingBuildings ? 'Loading buildings...' : 'Select a building'}</option>
                  {buildings.map((building) => (
                    <option key={building.buildingId} value={building.buildingId}>{building.buildingName}</option>
                  ))}
                </select>
              </div>

              <div className="request-form-field">
                <label htmlFor="request-budget">Budget Holder <span aria-hidden="true">*</span></label>
                <select
                  id="request-budget"
                  required
                  value={form.budgetId}
                  disabled={isLoadingLookups}
                  onChange={(event) => updateForm('budgetId', event.target.value)}
                >
                  <option value="">{isLoadingLookups ? 'Loading budget holders...' : 'Select a budget holder'}</option>
                  {budgets.map((budget) => (
                    <option key={budget.id} value={budget.id}>
                      {budget.firstName} {budget.lastName} — Cost code {budget.costCode}
                    </option>
                  ))}
                </select>
              </div>

              <div className="request-form-field">
                <label htmlFor="request-start-date">Request Start Date <span aria-hidden="true">*</span></label>
                <input
                  id="request-start-date"
                  type="datetime-local"
                  required
                  value={form.startDate}
                  onChange={(event) => {
                    endDateInput.current?.setCustomValidity('');
                    updateForm('startDate', event.target.value);
                  }}
                />
              </div>
              <div className="request-form-field">
                <label htmlFor="request-end-date">Request End Date <span aria-hidden="true">*</span></label>
                <input
                  id="request-end-date"
                  ref={endDateInput}
                  type="datetime-local"
                  required
                  min={form.startDate || undefined}
                  value={form.endDate}
                  onChange={(event) => {
                    endDateInput.current?.setCustomValidity('');
                    updateForm('endDate', event.target.value);
                  }}
                />
              </div>

              <fieldset className="request-form-field request-radio-field">
                <legend>Sink required <span aria-hidden="true">*</span></legend>
                <label>
                  <input
                    type="radio"
                    name="sinkRequired"
                    value="yes"
                    required
                    checked={form.isSinkRequired === true}
                    onChange={() => updateForm('isSinkRequired', true)}
                  />
                  Yes
                </label>
                <label>
                  <input
                    type="radio"
                    name="sinkRequired"
                    value="no"
                    required
                    checked={form.isSinkRequired === false}
                    onChange={() => updateForm('isSinkRequired', false)}
                  />
                  No
                </label>
              </fieldset>

              <fieldset className="request-form-field request-radio-field">
                <legend>Clinical couch required <span aria-hidden="true">*</span></legend>
                <label>
                  <input
                    type="radio"
                    name="clinicalCouchRequired"
                    value="yes"
                    required
                    checked={form.isClinicalCouchRequired === true}
                    onChange={() => updateForm('isClinicalCouchRequired', true)}
                  />
                  Yes
                </label>
                <label>
                  <input
                    type="radio"
                    name="clinicalCouchRequired"
                    value="no"
                    required
                    checked={form.isClinicalCouchRequired === false}
                    onChange={() => updateForm('isClinicalCouchRequired', false)}
                  />
                  No
                </label>
              </fieldset>

              <div className="request-form-field request-form-full-width">
                <label htmlFor="request-additional-info">Additional Info <span>(Optional)</span></label>
                <textarea
                  id="request-additional-info"
                  maxLength={30}
                  rows={4}
                  value={form.additionalInfo}
                  onChange={(event) => updateForm('additionalInfo', event.target.value)}
                />
                <small>Maximum 30 characters.</small>
              </div>
            </div>

            <div className="request-form-actions">
              <button className="request-cancel-button" type="button" onClick={handleCancel}>
                Cancel
              </button>
              <button className="request-submit-button" type="submit" disabled={isSubmitting || !requester}>
                {isSubmitting ? 'Submitting...' : 'Submit'}
              </button>
            </div>
          </form>
        </section>
      </main>
    </div>
  );
}
