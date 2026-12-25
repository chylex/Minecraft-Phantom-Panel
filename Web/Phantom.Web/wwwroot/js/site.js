// noinspection JSUnusedGlobalSymbols

window.matchMedia("screen and (max-width: 1000px)").addEventListener("change", e => {
	const menu = document.getElementById("sidebar-menu");
	
	if (!e.matches && menu && menu.matches(":popover-open")) {
		menu.hidePopover();
	}
});

function sidebarMenuToggled() {
	if (document.getElementById("sidebar-menu").matches(":popover-open")) {
		document.getElementById("content").setAttribute("inert", "true");
	}
	else {
		document.getElementById("content").removeAttribute("inert");
	}
}

function showModal(element) {
	element.showModal();
}

function closeModal(element) {
	element.close();
}

function hidePopover(element) {
	element.closest("[popover]")?.hidePopover();
}

function updateActiveTabIndicator(tabList, firstTime) {
	if (document.fonts.status === "loading") {
		document.fonts.ready.then(() => updateActiveTabIndicator(tabList, firstTime));
		return;
	}
	
	const indicator = tabList.querySelector(".tab-active-indicator");
	const activeTab = tabList.querySelector(".active");
	
	if (activeTab === null) {
		indicator.style.inlineSize = 0;
		indicator.style.transform = "none";
	}
	else {
		const tabRect = activeTab.getBoundingClientRect();
		const parentRect = activeTab.offsetParent.getBoundingClientRect();
		indicator.style.inlineSize = tabRect.width + "px";
		indicator.style.transform = "translateX(" + (tabRect.left - parentRect.left) + "px)";
	}
	
	if (firstTime) {
		setTimeout(() => indicator.classList.add("animated"), 50);
	}
}

/**
 * @param {HTMLButtonElement} button
 */
async function copyToClipboard(button) {
	if (button.getAttribute("data-clipboard-copying") !== null) {
		return;
	}
	
	button.setAttribute("data-clipboard-copying", "");
	try {
		const toCopy = button.getAttribute("data-clipboard");
		
		const originalText = button.textContent;
		const originalMinWidth = button.style.minWidth;
		
		try {
			await navigator.clipboard.writeText(toCopy);
		} catch (e) {
			console.error(e);
			alert("Could not copy to clipboard.");
			return;
		}
		
		button.style.minWidth = button.getBoundingClientRect().width + "px";
		button.textContent = "Copied!";
		
		await new Promise(resolve => setTimeout(resolve, 2000));
		
		button.textContent = originalText;
		button.style.minWidth = originalMinWidth;
	} finally {
		button.removeAttribute("data-clipboard-copying");
	}
}

function setClickableRowPointerEvents(value) {
	for (const clickableRow of document.querySelectorAll("a.clickable-row")) {
		clickableRow.style.pointerEvents = value;
	}
}

document.addEventListener("keydown", e => {
	if (e.key === "Alt") {
		setClickableRowPointerEvents("none");
	}
}, { passive: true });

document.addEventListener("keyup", e => {
	if (e.key === "Alt") {
		setClickableRowPointerEvents("auto");
	}
}, { passive: true });

document.addEventListener("input", e => {
	const target = e.target;
	
	if (target.tagName !== "INPUT" || target.getAttribute("type") !== "range") {
		return;
	}
	
	const valueRatio = (target.value - target.min) / (target.max - target.min);
	target.style.setProperty("--value-ratio", valueRatio);
}, { passive: true });
