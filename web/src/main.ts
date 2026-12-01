import { createApp } from 'vue'
import 'bootstrap/dist/css/bootstrap.min.css'
import './styles.css'
import App from './App.vue'
import { Router } from './router'
import { ApplyTheme, GetBrowserStorage, LoadTheme } from './utils/theme'

// Applied before mounting so the page does not show the wrong theme first.
ApplyTheme(document.documentElement, LoadTheme(GetBrowserStorage()))

createApp(App).use(Router).mount('#app')
