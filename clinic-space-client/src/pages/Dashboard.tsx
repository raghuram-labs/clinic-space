import { useCallback, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import './Dashboard.css';

interface SpaceRequest {
  requestId: string;
  requesterFirstName: string;
  requesterLastName: string;
  requesterEmail: string;
  region: string;
  site: string;
  building: string;
  buildingId: number;
  startDate: string;
  endDate: string;
  status: string | null;
  budgetId: number;
  budgetFirstName: string;
  budgetLastName: string;
  budgetEmail: string;
  costCode: number;
  isActive: boolean;
  isSinkRequired: boolean;
  isClinicalCouchRequired: boolean;
  additionalInfo: string;
  actionTakenBy: string | null;
  statusNotes: string | null;
  createdAt: string;
  updatedAt: string;
}

function formatDate(value: string): string {
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? value : date.toLocaleDateString();
}

function formatDateTime(value: string): string {
  const date = new Date(value);
  return Number.isNaN(date.getTime())
    ? value
    : date.toLocaleString(undefined, { dateStyle: 'medium', timeStyle: 'short' });
}

function ViewIcon() {
  return (
    <svg aria-hidden="true" viewBox="0 0 24 24" className="request-action-icon">
      <path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12Z" />
      <circle cx="12" cy="12" r="3" />
    </svg>
  );
}

export default function Dashboard() {
  const { user, session, signOut } = useAuth();
  const navigate = useNavigate();
  const [requests, setRequests] = useState<SpaceRequest[]>([]);
  const [selectedRequest, setSelectedRequest] = useState<SpaceRequest | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  const loadRequests = useCallback(async () => {
    if (!session?.accessToken || !user?.id) {
      setRequests([]);
      setIsLoading(false);
      setError('Your session is missing required account information. Please sign in again.');
      return;
    }

    setIsLoading(true);
    setError('');
    try {
      const isAdmin = user.roleDescription.trim().toLocaleLowerCase() === 'admin';
      const endpoint = isAdmin
        ? '/api/v1/space-request/all'
        : `/api/v1/space-request?UserId=${encodeURIComponent(user.id)}`;
      const response = await fetch(endpoint, {
        headers: { Authorization: `Bearer ${session.accessToken}` },
      });
      if (!response.ok) {
        throw new Error(`Unable to load clinic space requests (${response.status}).`);
      }

      const allRequests: SpaceRequest[] = await response.json();
      setRequests(allRequests.filter((request) => request.isActive === true));
    } catch (requestError) {
      setError(
        requestError instanceof Error
          ? requestError.message
          : 'Unable to load clinic space requests. Please try again.'
      );
    } finally {
      setIsLoading(false);
    }
  }, [session?.accessToken, user?.id, user?.roleDescription]);

  useEffect(() => {
    void loadRequests();
  }, [loadRequests]);

  useEffect(() => {
    if (!selectedRequest) return undefined;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === 'Escape') setSelectedRequest(null);
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [selectedRequest]);

  const handleSignOut = () => {
    signOut();
    navigate('/login', { replace: true });
  };

  return (
    <div className="dashboard">
      <header className="dashboard-header">
        <h1>Clinic Space</h1>
        <div className="dashboard-user">
          <span>
            {user?.firstName} {user?.lastName}
            {user?.roleDescription && <small> ({user.roleDescription})</small>}
          </span>
          <button onClick={handleSignOut}>Sign Out</button>
        </div>
      </header>
      <main className="dashboard-content">
        <div className="dashboard-title-row">
          <div>
            <h2>Dashboard</h2>
            <p>Welcome, {user?.firstName}!</p>
          </div>
          <button
            className="new-request-button"
            type="button"
            onClick={() => navigate('/requests/new')}
          >
            New Request
          </button>
        </div>

        <section className="requests-section" aria-labelledby="requests-heading">
          <h3 id="requests-heading">Clinical Space Requests</h3>
          {isLoading ? (
            <p role="status">Loading your requests...</p>
          ) : error ? (
            <div className="request-error" role="alert">
              <span>{error}</span>
              <button type="button" onClick={() => void loadRequests()}>Retry</button>
            </div>
          ) : requests.length === 0 ? (
            <p className="empty-requests">No Clinical Space requests to show</p>
          ) : (
            <div className="requests-table-wrapper">
              <table className="requests-table">
                <thead>
                  <tr>
                    <th scope="col">Request ID</th>
                    <th scope="col">Region</th>
                    <th scope="col">Site</th>
                    <th scope="col">Building</th>
                    <th scope="col">Start Date</th>
                    <th scope="col">End Date</th>
                    <th scope="col">Status</th>
                    <th scope="col"><span className="visually-hidden">Actions</span></th>
                  </tr>
                </thead>
                <tbody>
                  {requests.map((request) => (
                    <tr key={request.requestId}>
                      <td>{request.requestId}</td>
                      <td>{request.region}</td>
                      <td>{request.site}</td>
                      <td>{request.building}</td>
                      <td>{formatDate(request.startDate)}</td>
                      <td>{formatDate(request.endDate)}</td>
                      <td>{request.status || 'Pending'}</td>
                      <td>
                        <button
                          className="icon-button"
                          type="button"
                          aria-label={`View request ${request.requestId}`}
                          onClick={() => setSelectedRequest(request)}
                        >
                          <ViewIcon />
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>
      </main>

      {selectedRequest && (
        <div className="request-dialog-backdrop" onClick={() => setSelectedRequest(null)}>
          <section
            aria-labelledby="request-dialog-title"
            aria-modal="true"
            className="request-dialog"
            onClick={(event) => event.stopPropagation()}
            role="dialog"
          >
            <div className="request-dialog-header">
              <h2 id="request-dialog-title">Request {selectedRequest.requestId}</h2>
              <button
                aria-label="Close request details"
                className="dialog-close-button"
                onClick={() => setSelectedRequest(null)}
                type="button"
              >
                X
              </button>
            </div>
            <dl className="request-details">
              <dt>Requested by</dt>
              <dd>
                {selectedRequest.requesterFirstName} {selectedRequest.requesterLastName}
                {' '}({selectedRequest.requesterEmail})
              </dd>
              <dt>Region</dt><dd>{selectedRequest.region}</dd>
              <dt>Site</dt><dd>{selectedRequest.site}</dd>
              <dt>Building</dt><dd>{selectedRequest.building}</dd>
              <dt>Start date and time</dt><dd>{formatDateTime(selectedRequest.startDate)}</dd>
              <dt>End date and time</dt><dd>{formatDateTime(selectedRequest.endDate)}</dd>
              <dt>Status</dt><dd>{selectedRequest.status || 'Pending'}</dd>
              <dt>Request active</dt><dd>{selectedRequest.isActive ? 'Yes' : 'No'}</dd>
              <dt>Budget contact</dt>
              <dd>
                {selectedRequest.budgetFirstName} {selectedRequest.budgetLastName}
                {' '}({selectedRequest.budgetEmail})
              </dd>
              <dt>Cost code</dt><dd>{selectedRequest.costCode}</dd>
              <dt>Sink required</dt><dd>{selectedRequest.isSinkRequired ? 'Yes' : 'No'}</dd>
              <dt>Clinical couch required</dt>
              <dd>{selectedRequest.isClinicalCouchRequired ? 'Yes' : 'No'}</dd>
              <dt>Additional information</dt><dd>{selectedRequest.additionalInfo || 'None'}</dd>
              <dt>Status notes</dt><dd>{selectedRequest.statusNotes || 'None'}</dd>
            </dl>
          </section>
        </div>
      )}
    </div>
  );
}
