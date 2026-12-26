import { AppLanguage } from 'app/core/i18n/language.store';
import 'app/features/authentication/google-login/google-identity.types';

const GIS_SCRIPT_BASE = 'https://accounts.google.com/gsi/client';

export function gisScriptSrc(locale: AppLanguage): string {
  return `${GIS_SCRIPT_BASE}?hl=${locale}`;
}

export async function loadGoogleIdentityServices(locale: AppLanguage): Promise<void> {
  const src = gisScriptSrc(locale);
  const existingScript = document.querySelector<HTMLScriptElement>(`script[src^="${GIS_SCRIPT_BASE}"]`);
  if (
    existingScript !== null &&
    existingScript.getAttribute('src') === src &&
    window.google?.accounts.id !== undefined
  ) {
    return;
  }

  if (existingScript !== null) existingScript.remove();
  window.google = undefined;

  await new Promise<void>((resolve, reject) => {
    const script = document.createElement('script');
    script.src = src;
    script.async = true;
    script.defer = true;
    script.onload = () => resolve();
    script.onerror = () => reject(new Error('Google Identity Services failed to load.'));
    document.head.appendChild(script);
  });
}
