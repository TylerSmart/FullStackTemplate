/**
 * Project-specific branding constants.
 *
 * When initializing a new project from this template (or maintaining a downstream fork),
 * keep all frontend brand names, icons, and localStorage prefixes in this file so shared
 * components and services merge cleanly without conflicts.
 */
export const APP_NAME = 'FullStackTemplate';
export const APP_STORAGE_PREFIX = 'full-stack-template';
export const APP_BRAND_ICON = 'checklist';
export const APP_BRAND_MARK_SRC: string | null = 'branding/mark-current-color.svg';
export const APP_BRAND_MARK_LIGHT_SRC: string | null = 'branding/mark-mono-black.svg';
export const APP_LOGIN_SUBTITLE = 'Sign in to manage your workspace and tasks';
export const APP_REGISTER_SUBTITLE = 'Create an account to get started with FullStackTemplate';
export const APP_PWA_SUBTITLE = 'Add to your Home Screen for quick, full-screen access';
export const APP_PUSH_DESCRIPTION =
  'Receive real-time push notifications on this device—even when the app is closed.';
export const APP_PWA_SUPPRESS_UPDATE_URL_SEGMENTS: readonly string[] = [];

export const APP_PREVIEW_HEADING = 'FullStackTemplate Workspace';
export const APP_PREVIEW_CHIP = 'On Track';
export const APP_PREVIEW_BODY =
  'Preview how your Material 3 palette and typography look across tasks, dialogs, and navigation.';
export const APP_PREVIEW_PRIMARY_ICON = 'add';
export const APP_PREVIEW_PRIMARY_LABEL = 'New Task';
export const APP_PREVIEW_SECONDARY_ICON = 'check_circle';
export const APP_PREVIEW_SECONDARY_LABEL = 'Complete';

export const APP_FONT_SAMPLES: Readonly<
  Record<'roboto' | 'roboto-mono' | 'caveat' | 'share-tech' | 'pacifico', string>
> = {
  roboto: 'Ship v2.0 release checklist and verify deployment',
  'roboto-mono': 'status: ready · priority: high · #104',
  caveat: 'Quick team standup & planning notes',
  'share-tech': 'SPRINT 04 // 12 COMPLETED // 0 BLOCKED',
  pacifico: 'Welcome to Your Workspace',
};

export const APP_MCP_DESCRIPTION =
  'Personal access tokens allow external tools and AI agents (such as Antigravity, Claude Desktop, or Open WebUI) to securely connect to FullStackTemplate via the Model Context Protocol (MCP).';
export const APP_MCP_PLACEHOLDER = 'e.g. Antigravity Agent';
export const APP_MCP_CAPABILITIES: readonly { readonly icon: string; readonly label: string }[] = [
  { icon: 'checklist', label: 'Tasks & Search' },
  { icon: 'manage_accounts', label: 'Account Context' },
  { icon: 'bolt', label: 'Streamable HTTP' },
];
