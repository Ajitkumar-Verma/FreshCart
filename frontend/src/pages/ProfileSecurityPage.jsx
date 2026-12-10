import { AccountPageLayout } from "../components/account/AccountPageLayout";
import { AccountSecurity } from "../features/AccountSecurity";
export function ProfileSecurityPage({ onNavigate, section }) {
  return (
    <AccountPageLayout
      title={section === "email" ? "Email verification" : "Active sign-ins"}
      onNavigate={onNavigate}
    >
      <AccountSecurity section={section} />
    </AccountPageLayout>
  );
}
