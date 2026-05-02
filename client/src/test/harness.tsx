import { translateText, type Text, type Translate } from '../i18n/i18n';

export const translate: Translate = (key, ...params) => translateText({ key, params: params[0] } as Text);
