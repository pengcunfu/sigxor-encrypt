(() => {
  'use strict';

  const KINDS = [
    { value: 'base64', label: 'Base64', description: 'Base64 编码 / 解码，按所选字符编码处理文本。' },
    { value: 'url', label: 'URL 编码', description: 'URL 百分号编码 / 解码（解码时 + 视为空格）。' },
    { value: 'hex', label: 'Hex', description: '文本与十六进制字符串互转，忽略空格、连字符与冒号。' },
    { value: 'unicode', label: 'Unicode', description: '文本与 \\uXXXX 转义序列互转。' },
    { value: 'html', label: 'HTML 实体', description: 'HTML 实体编码 / 解码。' },
    { value: 'aes', label: 'AES-256-CBC', description: 'AES-256-CBC 加密 / 解密（PKCS7 填充，密钥由 SHA256 派生，随机 IV 随密文一起做 Base64）。' },
    { value: 'xor', label: 'XOR', description: '文本按密钥循环异或，密文以十六进制表示。' },
    { value: 'hash', label: '哈希', description: '计算文本的 MD5 / SHA1 / SHA256 / SHA384 / SHA512 摘要（大写十六进制）。' },
    { value: 'time', label: 'Unix 时间', description: 'Unix 时间戳与本地 / UTC 时间互转。' },
  ];

  const DEFAULT_ENCODINGS = ['UTF-8', 'UTF-16LE', 'UTF-16BE', 'GBK', 'ASCII'];
  const DEFAULT_ALGORITHMS = ['MD5', 'SHA1', 'SHA256', 'SHA384', 'SHA512'];

  const bridge = window.chrome && window.chrome.webview ? window.chrome.webview : null;

  const els = {
    kind: document.getElementById('kind'),
    kindDescription: document.getElementById('kindDescription'),
    optionsCard: document.getElementById('optionsCard'),
    encodingPanel: document.getElementById('encodingPanel'),
    encoding: document.getElementById('encoding'),
    algorithmPanel: document.getElementById('algorithmPanel'),
    algorithm: document.getElementById('algorithm'),
    passwordPanel: document.getElementById('passwordPanel'),
    password: document.getElementById('password'),
    millisecondsPanel: document.getElementById('millisecondsPanel'),
    milliseconds: document.getElementById('milliseconds'),
    input: document.getElementById('input'),
    output: document.getElementById('output'),
    primaryAction: document.getElementById('primaryAction'),
    secondaryAction: document.getElementById('secondaryAction'),
    nowButton: document.getElementById('nowButton'),
    swapButton: document.getElementById('swapButton'),
    copyButton: document.getElementById('copyButton'),
    clearButton: document.getElementById('clearButton'),
    status: document.getElementById('status'),
  };

  let requestId = 0;
  let latestExecuteId = 0;

  function post(message) {
    if (bridge) {
      bridge.postMessage(message);
    }
  }

  function currentKind() {
    return KINDS.find((item) => item.value === els.kind.value) || KINDS[0];
  }

  function fillSelect(select, values, selectedIndex) {
    select.innerHTML = '';
    values.forEach((value) => {
      const option = document.createElement('option');
      option.value = value;
      option.textContent = value;
      select.appendChild(option);
    });
    if (values.length > 0) {
      select.selectedIndex = Math.min(Math.max(selectedIndex, 0), values.length - 1);
    }
  }

  function setStatus(text, isError) {
    els.status.textContent = text || '';
    els.status.classList.toggle('error', Boolean(isError));
  }

  function updateUi() {
    const kind = currentKind();
    const value = kind.value;

    els.kindDescription.textContent = kind.description;

    const showsEncoding = value === 'base64' || value === 'hex' || value === 'aes' || value === 'xor' || value === 'hash';
    const showsPassword = value === 'aes' || value === 'xor';
    const showsHash = value === 'hash';
    const showsTime = value === 'time';
    const showsPair = !showsHash && !showsTime;

    els.encodingPanel.hidden = !showsEncoding;
    els.algorithmPanel.hidden = !showsHash;
    els.passwordPanel.hidden = !showsPassword;
    els.millisecondsPanel.hidden = !showsTime;
    els.optionsCard.hidden = !(showsEncoding || showsPassword || showsHash || showsTime);

    els.primaryAction.hidden = !(showsPair || showsHash || showsTime);
    els.secondaryAction.hidden = !(showsPair || showsTime);
    els.nowButton.hidden = !showsTime;

    if (showsHash) {
      els.primaryAction.textContent = '计算哈希';
    } else if (showsTime) {
      els.primaryAction.textContent = '时间戳 → 时间';
      els.secondaryAction.textContent = '时间 → 时间戳';
    } else {
      const crypt = value === 'aes' || value === 'xor';
      els.primaryAction.textContent = crypt ? '加密' : '编码';
      els.secondaryAction.textContent = crypt ? '解密' : '解码';
    }

    setStatus('', false);
  }

  function run(operation) {
    const id = ++requestId;
    latestExecuteId = id;
    post({
      type: 'execute',
      requestId: id,
      kind: currentKind().value,
      operation,
      input: els.input.value,
      encoding: els.encoding.value || 'UTF-8',
      password: els.password.value,
      algorithm: els.algorithm.value || 'SHA256',
      useMilliseconds: els.milliseconds.checked,
    });
  }

  function clearAll() {
    els.input.value = '';
    els.output.value = '';
    setStatus('', false);
    els.input.focus();
  }

  function copyOutput() {
    const text = els.output.value;
    if (!text) {
      setStatus('没有可复制的内容', false);
      return;
    }
    post({ type: 'copy', requestId: ++requestId, text });
  }

  function handleAction(action) {
    switch (action) {
      case 'clear':
        clearAll();
        break;
      case 'exit':
        post({ type: 'exit' });
        break;
      case 'checkUpdate':
        post({ type: 'checkUpdate' });
        break;
      case 'about':
        post({ type: 'about' });
        break;
      default:
        break;
    }
  }

  // ---------- 菜单 ----------
  const menus = Array.from(document.querySelectorAll('[data-menu]'));

  function closeMenus(except) {
    menus.forEach((menu) => {
      if (menu !== except) {
        menu.classList.remove('open');
        const button = menu.querySelector('.menu-button');
        if (button) button.setAttribute('aria-expanded', 'false');
      }
    });
  }

  menus.forEach((menu) => {
    const button = menu.querySelector('.menu-button');
    const popup = menu.querySelector('.menu-popup');
    if (!button || !popup) return;

    button.addEventListener('click', (event) => {
      event.stopPropagation();
      const willOpen = !menu.classList.contains('open');
      closeMenus(menu);
      menu.classList.toggle('open', willOpen);
      button.setAttribute('aria-expanded', String(willOpen));
    });

    menu.addEventListener('mouseenter', () => {
      if (menus.some((other) => other.classList.contains('open')) && !menu.classList.contains('open')) {
        closeMenus(menu);
        menu.classList.add('open');
        button.setAttribute('aria-expanded', 'true');
      }
    });

    popup.addEventListener('click', (event) => {
      const item = event.target.closest('[data-action]');
      if (!item) return;
      event.stopPropagation();
      closeMenus();
      handleAction(item.dataset.action);
    });
  });

  document.addEventListener('click', () => closeMenus());
  document.addEventListener('keydown', (event) => {
    if (event.key === 'Escape') closeMenus();
  });

  // ---------- 事件绑定 ----------
  els.kind.addEventListener('change', updateUi);
  els.primaryAction.addEventListener('click', () => {
    const value = currentKind().value;
    run(value === 'hash' ? 'hash' : value === 'time' ? 'todate' : 'encode');
  });
  els.secondaryAction.addEventListener('click', () => {
    run(currentKind().value === 'time' ? 'tounix' : 'decode');
  });
  els.nowButton.addEventListener('click', () => run('now'));
  els.swapButton.addEventListener('click', () => {
    const input = els.input.value;
    els.input.value = els.output.value;
    els.output.value = input;
    setStatus('', false);
  });
  els.copyButton.addEventListener('click', copyOutput);
  els.clearButton.addEventListener('click', clearAll);

  // ---------- 与宿主通信 ----------
  if (bridge) {
    bridge.addEventListener('message', (event) => {
      const message = event.data;
      if (!message || typeof message !== 'object') return;

      switch (message.type) {
        case 'init':
          fillSelect(els.encoding, Array.isArray(message.encodings) ? message.encodings : DEFAULT_ENCODINGS, 0);
          fillSelect(els.algorithm, Array.isArray(message.algorithms) ? message.algorithms : DEFAULT_ALGORITHMS, 2);
          break;
        case 'executeResult':
          if (message.requestId !== latestExecuteId) return;
          if (message.ok) {
            els.output.value = message.text || '';
            setStatus('完成', false);
          } else {
            setStatus(message.error || '操作失败', true);
          }
          break;
        case 'copyResult':
          if (message.ok) {
            setStatus('已复制到剪贴板', false);
          } else {
            setStatus(message.message || '复制失败', true);
          }
          break;
        default:
          break;
      }
    });
  }

  // ---------- 初始化 ----------
  KINDS.forEach((item) => {
    const option = document.createElement('option');
    option.value = item.value;
    option.textContent = item.label;
    els.kind.appendChild(option);
  });
  els.kind.selectedIndex = 0;
  fillSelect(els.encoding, DEFAULT_ENCODINGS, 0);
  fillSelect(els.algorithm, DEFAULT_ALGORITHMS, 2);
  updateUi();
  els.input.focus();
  post({ type: 'ready' });
})();
