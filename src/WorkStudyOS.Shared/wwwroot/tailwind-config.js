/** @type {import('tailwindcss').Config} */
globalThis.tailwind = globalThis.tailwind || {};
globalThis.tailwind.config = {
  darkMode: 'class',
  theme: {
    extend: {
      colors: {
        'study-container': '#D1FAE5',
        'on-study-container': '#064E3B',
        'work-container': '#FEF3C7',
        'on-work-container': '#78350F',
        'class-container': '#E0E7FF',
        'on-class-container': '#312E81',
        'light-primary': '#003441',
        'light-on-primary': '#FFFFFF',
        'light-primary-container': '#0F4C5C',
        'light-on-primary-container': '#DCF5FF',
        'light-secondary': '#A04100',
        'light-on-secondary': '#FFFFFF',
        'light-secondary-container': '#FFDBCC',
        'light-on-secondary-container': '#5E2300',
        'light-tertiary': '#482700',
        'light-on-tertiary': '#FFFFFF',
        'light-error': '#BA1A1A',
        'light-on-error': '#FFFFFF',
        'light-error-container': '#FFDAD6',
        'light-on-error-container': '#93000A',
        'light-background': '#F9F9FA',
        'light-on-background': '#191C1D',
        'light-surface': '#F9F9FA',
        'light-surface-container-lowest': '#FFFFFF',
        'light-surface-container-low': '#F3F4F5',
        'light-surface-container': '#EDEEEF',
        'light-surface-container-high': '#E7E8E9',
        'light-on-surface': '#191C1D',
        'light-surface-variant': '#DCE4E7',
        'light-on-surface-variant': '#40484B',
        'light-outline': '#70787C',
        'light-outline-variant': '#C0C8CB',
        'dark-primary': '#9ACEE1',
        'dark-on-primary': '#003542',
        'dark-primary-container': '#0F4C5C',
        'dark-on-primary-container': '#DCF5FF',
        'dark-secondary': '#FFB693',
        'dark-on-secondary': '#562000',
        'dark-secondary-container': '#7A3000',
        'dark-on-secondary-container': '#FFDBCC',
        'dark-tertiary': '#F3BC87',
        'dark-on-tertiary': '#492901',
        'dark-error': '#FFB4AB',
        'dark-on-error': '#690005',
        'dark-error-container': '#93000A',
        'dark-on-error-container': '#FFDAD6',
        'dark-background': '#111415',
        'dark-on-background': '#E1E2E4',
        'dark-surface': '#111415',
        'dark-surface-container-lowest': '#0C0F10',
        'dark-surface-container-low': '#191C1D',
        'dark-surface-container': '#1D2021',
        'dark-surface-container-high': '#282A2B',
        'dark-on-surface': '#E1E2E4',
        'dark-surface-variant': '#40484B',
        'dark-on-surface-variant': '#C0C8CB',
        'dark-outline': '#8A9295',
        'dark-outline-variant': '#40484B'
      },
      borderRadius: {
        'sm': '8px',
        'DEFAULT': '10px',
        'md': '12px',
        'lg': '16px',
        'xl': '20px',
        'full': '9999px'
      },
      spacing: {
        'gutter-xs': '4px',
        'gutter-sm': '8px',
        'gutter-md': '16px',
        'gutter-lg': '24px',
        'gutter-xl': '32px',
        'page-margin': '20px',
        'section': '24px'
      },
      fontFamily: {
        'display': ['"Afacad Flux"', 'sans-serif'],
        'headline': ['"Afacad Flux"', 'sans-serif'],
        'title': ['"Instrument Sans"', 'sans-serif'],
        'body': ['"Instrument Sans"', 'sans-serif'],
        'label': ['"Instrument Sans"', 'sans-serif'],
        'mono': ['"Source Code Pro"', 'monospace']
      },
      fontSize: {
        'display-lg': ['36px', { lineHeight: '42px', letterSpacing: '-0.75px', fontWeight: '700' }],
        'display-lg-mobile': ['28px', { lineHeight: '34px', letterSpacing: '-0.5px', fontWeight: '700' }],
        'headline-lg': ['24px', { lineHeight: '30px', letterSpacing: '-0.4px', fontWeight: '700' }],
        'headline-md': ['20px', { lineHeight: '26px', letterSpacing: '-0.25px', fontWeight: '600' }],
        'title-md': ['16px', { lineHeight: '22px', letterSpacing: '-0.1px', fontWeight: '600' }],
        'body-md': ['14px', { lineHeight: '20px', letterSpacing: '0px', fontWeight: '400' }],
        'body-sm': ['13px', { lineHeight: '18px', letterSpacing: '0px', fontWeight: '400' }],
        'label-lg': ['14px', { lineHeight: '18px', letterSpacing: '0px', fontWeight: '600' }],
        'label-sm': ['11px', { lineHeight: '14px', letterSpacing: '0.2px', fontWeight: '600' }],
        'mono-md': ['13px', { lineHeight: '18px', letterSpacing: '0px', fontWeight: '600' }]
      },
      transitionDuration: {
        'state-change': '120ms',
        'surface-enter': '240ms',
        'surface-exit': '160ms'
      },
      transitionDelay: {
        'state-change': '0ms',
        'surface-enter': '0ms',
        'surface-exit': '0ms'
      },
      transitionTimingFunction: {
        'state-change': 'ease-out',
        'surface-enter': 'cubic-bezier(0.2, 0, 0, 1)',
        'surface-exit': 'cubic-bezier(0.3, 0, 1, 1)'
      }
    }
  }
};
if (typeof module !== 'undefined') module.exports = globalThis.tailwind.config;
