import { useProfile } from "../hooks/useProfile";
import { ProfileAvatar } from "../components/account/ProfileAvatar";
import { Button } from "../components/ui/Button";
import { routes } from "../constants/routes";

export function ProfilePage({ onNavigate, onSignedOut }) {
  const { profile, loading, error } = useProfile();
  const actions = [
    [
      routes.rewards,
      "Rewards wallet",
      "View your points, redemption history and reward adjustments.",
    ],
    [
      routes.profileEdit,
      "Personal details",
      "Update your name, email and phone number.",
    ],
    [
      routes.profilePicture,
      "Profile picture",
      "Add or replace the photo shown in your account.",
    ],
    [
      routes.profilePassword,
      "Change password",
      "Choose a new password for your account.",
    ],
    [
      routes.profileEmail,
      "Email verification",
      "Check your email status and request a verification link.",
    ],
    [
      routes.profileSessions,
      "Active sign-ins",
      "Review and end other signed-in sessions.",
    ],
    [
      routes.addresses,
      "Delivery addresses",
      "View and manage your delivery locations.",
    ],
  ];
  return (
    <section className="section account-page">
      <p className="eyebrow">YOUR ACCOUNT</p>
      <h1>Your profile</h1>
      {loading ? (
        <p role="status">Loading profile…</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : (
        <>
          <div className="account-summary card">
            <ProfileAvatar profile={profile} />
            <div>
              <h2>{profile.displayName}</h2>
              <p>{profile.email}</p>
              <p className="muted">
                {profile.phoneNumber || "No phone number added"}
              </p>
            </div>
            <Button
              variant="secondary"
              onClick={() => onNavigate(routes.profileEdit)}
            >
              Edit personal details
            </Button>
          </div>
          <div className="account-links">
            {actions.map(([route, title, description]) => (
              <button
                key={route}
                className="account-link card"
                onClick={() => onNavigate(route)}
              >
                <strong>
                  {title}
                  <span aria-hidden="true">›</span>
                </strong>
                <span>{description}</span>
              </button>
            ))}
          </div>
        </>
      )}
      <div className="account-form-actions">
        <Button variant="secondary" onClick={() => onSignedOut()}>
          Sign out
        </Button>
      </div>
    </section>
  );
}
