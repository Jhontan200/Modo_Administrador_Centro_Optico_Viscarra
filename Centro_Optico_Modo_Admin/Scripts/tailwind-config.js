// Scripts/tailwind-config.js
tailwind.config = {
    darkMode: "class",
    theme: {
        extend: {
            colors: {
                // Color principal: Rojo Intenso
                "primary": "#ba1414",
                "primary-dark": "#8e0f0f",

                // Fondos y Superficies: Negro y variaciones
                "background-light": "#fafafa", // Un gris casi blanco para el modo claro
                "background-dark": "#070707",  // El negro principal que pediste

                // Sidebar y navegación
                "sidebar-dark": "#070707",
                "sidebar-hover": "#1a1a1a",

                // Acentos y estados
                "card-accent": "#ba1414",
                "text-cream": "#F5F5F5",
                "dark-surface": "#121212", // Ideal para tarjetas sobre fondo negro
            },
            fontFamily: {
                "display": ["Plus Jakarta Sans", "sans-serif"]
            },
            borderRadius: {
                "DEFAULT": "1rem",
                "lg": "2rem",
                "xl": "3rem",
                "full": "9999px"
            },
        },
    },
}