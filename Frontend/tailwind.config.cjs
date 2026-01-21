/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./components/**/*.{js,ts,jsx,tsx,mdx}",
    "./app/**/*.{js,ts,jsx,tsx,mdx}",
    "./node_modules/@heroui/react/dist/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      screen: {
        xs: "480px",
        sm: "640px",
        md: "768px",
        lg: "1024px",
        xl: "1280px",
        "2xl": "1536px",
      },
      fontFamily: {
        sans: ["var(--font-sans)"],
        mono: ["var(--font-geist-mono)"],
      },
      colors: {
        izired: "#FF3B30",
        "izired-50": "#FFCAC7",
        izigreen: "#34C759",
        "izigreen-50": "#CFF8D9",
        iziblue: "#007AFF",
        "iziblue-50": "#A8CAF0",
        izinavy: "#032973",
        izigray: "#A2A2A2",
        "izigray-25": "#f8f8f8",
        "izigray-50": "#D1D1D1",
        "izigray-100": "#a0a0a8",
        "izigray-200": "#3f3f46",
        "izigray-300": "#52565a",
        iziindigo: "#5856D6",
        "iziindigo-25": "#F6F7FE",
        "iziindigo-50": "#CAC9FC",
        izibrown: "#946565",
        iziblack: "#18181b",
        "iziblack-100": "#27272a",
        "iziblack-semi": "rgba(0, 0, 0, 0.04)",
      },
    },
  },
  darkMode: "class",
  plugins: [],
};
