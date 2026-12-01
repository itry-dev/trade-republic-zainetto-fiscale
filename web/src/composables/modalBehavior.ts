import { onMounted, onUnmounted } from 'vue'

// #region UseModalBehavior
/**
 * Shared behavior of the app's modals, which are rendered with v-if instead of Bootstrap's JavaScript:
 * blocks page scrolling while the modal is open and calls <onEscape> when the Escape key is pressed.
 * Must be called from a component's setup.
 */
export function UseModalBehavior(onEscape: () => void): void {
  const onKeyDown = (event: KeyboardEvent): void => {
    if (event.key === 'Escape') {
      onEscape()
    }
  }

  onMounted(() => {
    document.body.classList.add('modal-open')
    window.addEventListener('keydown', onKeyDown)
  })

  onUnmounted(() => {
    document.body.classList.remove('modal-open')
    window.removeEventListener('keydown', onKeyDown)
  })
}
// #endregion
