'use strict';
(() => {
  const bridge = window.windowFrame;
  if (!bridge) return;
  const frame = document.getElementById('window-frame');
  const toggle = frame.querySelector('[data-frame="toggle"]');
  function render({maximized, fullscreen}) {
    frame.hidden = fullscreen;
    frame.classList.toggle('maximized', maximized);
    toggle.title = maximized ? '还原窗口' : '最大化';
    toggle.setAttribute('aria-label', toggle.title);
    window.previewI18n.apply(frame);
  }
  for (const button of frame.querySelectorAll('button')) {
    button.onclick = () => bridge.control(button.dataset.frame);
  }
  bridge.observe(render);
  bridge.control('state').then(render);
})();
