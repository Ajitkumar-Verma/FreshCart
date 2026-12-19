import { useEffect, useState } from "react";
import { AccountSecurity } from "../../components/account/AccountSecurity";
import { ProfileAvatar } from "../../components/account/ProfileAvatar";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { ConfirmDialog } from "../../components/ConfirmDialog";
import { Icon } from "../../components/Icon";
import { Modal } from "../../components/Modal";
import { Skeleton } from "../../components/Skeleton";
import { routes } from "../../config/routes";
import { PasswordChangeForm } from "../../forms/PasswordChangeForm";
import { ProfileEditForm } from "../../forms/ProfileEditForm";
import { ProfilePictureForm } from "../../forms/ProfilePictureForm";
import { profileApi } from "../../api/profileApi";
import { useProfile } from "../../hooks/useProfile";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations";
import { profileEvents } from "../../utils/profileEvents";
import { toast } from "../../utils/toast";

const tiles = [
  ["package", routes.orders, "acct.tile.orders"],
  ["pin", routes.addresses, "acct.tile.addresses"],
  ["heart", routes.wishlists, "acct.tile.wishlists"],
  ["gift", routes.rewards, "acct.tile.rewards"],
  ["bell", routes.notifications, "acct.tile.notifications"],
];

/**
 * The profile page. `initial` lets the older profile routes open straight onto a tab or modal:
 * closing a modal opened that way returns to the plain profile route.
 */
export function ProfilePage({ onNavigate, onSignedOut, initial = {} }) {
  const { profile, loading, error } = useProfile();
  const verification = useResource("/api/account/email-verification", { errorPage: false });
  const [tab, setTab] = useState(initial.tab || "overview");
  const [modal, setModal] = useState(initial.modal || null);
  useEffect(() => {
    if (error) window.dispatchEvent(new CustomEvent("freshcart:load-failed"));
  }, [error]);

  const close = () => {
    setModal(null);
    if (initial.modal) onNavigate(routes.profile);
  };
  const checks = profile
    ? [
        ["acct.score.picture", profile.hasProfilePicture, () => setModal("picture")],
        ["acct.score.phone", Boolean(profile.phoneNumber), () => setModal("edit")],
        ["acct.score.email", Boolean(verification.data?.verified), () => setTab("security")],
      ]
    : [];
  const score = checks.length ? Math.round((checks.filter(([, done]) => done).length / checks.length) * 100) : 0;
  const tabs = [
    ["overview", "acct.tab.overview"],
    ["details", "acct.tab.details"],
    ["security", "acct.tab.security"],
  ];

  if (loading || !profile)
    return (
      <section className="section account-page acct-page" aria-busy="true">
        <div className="card acct-hero">
          <Skeleton height={150} radius="18px" />
        </div>
        <Skeleton height={44} />
      </section>
    );

  return (
    <section className="section account-page acct-page">
      <p className="eyebrow">{translate("acct.profile.eyebrow")}</p>
      <section className="card acct-hero" aria-labelledby="acct-profile-name">
        <div className="acct-hero__banner" aria-hidden="true" />
        <div className="acct-hero__body">
          <button type="button" className="acct-hero__avatar" onClick={() => setModal("picture")} aria-label={translate("acct.picture.change")}>
            <ProfileAvatar profile={profile} large />
            <span className="acct-hero__camera"><Icon name="edit" size={16} /></span>
          </button>
          <div className="acct-hero__who">
            <h1 id="acct-profile-name">{profile.displayName}</h1>
            <p>{profile.email}</p>
            <p className="muted">{profile.phoneNumber || translate("acct.profile.noPhone")}</p>
          </div>
          <div className="acct-hero__actions">
            <Button variant="secondary" icon="edit" onClick={() => setModal("edit")}>
              {translate("acct.profile.edit")}
            </Button>
            {onSignedOut && (
              <Button variant="ghost" icon="logout" onClick={() => onSignedOut()}>
                {translate("nav.signOut")}
              </Button>
            )}
          </div>
        </div>
        <div className="acct-score">
          <div className="acct-score__ring" style={{ "--score": score }} role="img" aria-label={translate("acct.score.label", { score })}>
            <strong>{score}%</strong>
          </div>
          <div className="acct-score__body">
            <h2>{translate("acct.score.title")}</h2>
            <ul>
              {checks.map(([label, done, fix]) => (
                <li key={label} className={done ? "is-done" : ""}>
                  <Icon name={done ? "success" : "alert"} size={18} />
                  <span>{translate(label)}</span>
                  {!done && (
                    <button type="button" className="text-button" onClick={fix}>
                      {translate("acct.score.fix")}
                    </button>
                  )}
                </li>
              ))}
            </ul>
          </div>
        </div>
      </section>

      <div className="tabs" role="tablist" aria-label={translate("acct.profile.sections")}>
        {tabs.map(([key, label]) => (
          <button key={key} type="button" role="tab" aria-selected={tab === key} className={tab === key ? "tab--active" : ""} onClick={() => setTab(key)}>
            {translate(label)}
          </button>
        ))}
      </div>

      {tab === "overview" && (
        <div className="acct-tiles">
          {tiles.map(([icon, route, label]) => (
            <button key={route} type="button" className="card acct-tile" onClick={() => onNavigate(route)}>
              <span className="acct-tile__icon"><Icon name={icon} size={22} /></span>
              <strong>{translate(label)}</strong>
              <span className="muted">{translate(label + "Text")}</span>
              <Icon name="chevronRight" size={18} />
            </button>
          ))}
        </div>
      )}

      {tab === "details" && (
        <div className="acct-columns">
          <section className="card acct-panel">
            <header className="acct-panel__head">
              <div><h2>{translate("acct.profile.detailsTitle")}</h2></div>
              <Button variant="secondary" size="small" icon="edit" onClick={() => setModal("edit")}>{translate("acct.edit")}</Button>
            </header>
            <dl className="acct-facts">
              <div><dt>{translate("acct.profile.name")}</dt><dd>{profile.displayName}</dd></div>
              <div><dt>{translate("acct.profile.email")}</dt><dd>{profile.email}</dd></div>
              <div><dt>{translate("acct.profile.phone")}</dt><dd>{profile.phoneNumber || "—"}</dd></div>
            </dl>
          </section>
          <section className="card acct-panel">
            <header className="acct-panel__head">
              <div><h2>{translate("acct.picture.title")}</h2></div>
            </header>
            <div className="acct-picture-preview">
              <ProfileAvatar profile={profile} large />
              <p className="muted">{translate("acct.picture.intro")}</p>
            </div>
            <div className="workflow-actions">
              <Button variant="secondary" icon="edit" onClick={() => setModal("picture")}>{translate("acct.picture.change")}</Button>
              {profile.hasProfilePicture && (
                <Button variant="ghost" className="danger-text" icon="trash" onClick={() => setModal("pictureRemove")}>
                  {translate("acct.picture.remove")}
                </Button>
              )}
            </div>
          </section>
        </div>
      )}

      {tab === "security" && (
        <>
          {verification.data && !verification.data.verified && (
            <Alert type="warning">{translate("acct.security.notVerifiedBanner")}</Alert>
          )}
          <AccountSecurity
            verification={verification.data}
            onVerificationChanged={verification.refresh}
            onChangePassword={() => setModal("password")}
          />
        </>
      )}

      {modal === "edit" && (
        <Modal title={translate("acct.profile.edit")} onClose={close}>
          <ProfileEditForm profile={profile} onSaved={close} onCancel={close} />
        </Modal>
      )}
      {modal === "picture" && (
        <Modal title={translate("acct.picture.title")} onClose={close}>
          <ProfilePictureForm profile={profile} onSaved={close} onCancel={close} />
        </Modal>
      )}
      {modal === "pictureRemove" && (
        <ConfirmDialog
          title={translate("acct.picture.remove")}
          message={translate("acct.picture.removeConfirm")}
          confirmLabel={translate("acct.picture.remove")}
          onClose={close}
          onConfirm={async () => {
            await profileApi.removePicture();
            profileEvents.changed();
            toast.success(translate("acct.picture.removed"));
          }}
        />
      )}
      {modal === "password" && (
        <Modal title={translate("acct.password.submit")} onClose={close}>
          <PasswordChangeForm onChanged={(message) => onSignedOut?.(message)} onCancel={close} />
        </Modal>
      )}
    </section>
  );
}
