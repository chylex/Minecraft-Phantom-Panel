// noinspection JSUnusedGlobalSymbols

window.matchMedia("screen and (max-width: 1000px)").addEventListener("change", e => {
	const menu = document.getElementById("sidebar-menu");
	
	if (!e.matches && menu && menu.matches(":popover-open")) {
		menu.hidePopover();
	}
});

function showModal(element) {
	element.showModal();
}

function closeModal(element) {
	element.close();
}

function hidePopover(element) {
	element.closest("[popover]")?.hidePopover();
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
		
		button.style.minWidth = button.offsetWidth + "px";
		button.textContent = "Copied!";
		
		await new Promise(resolve => setTimeout(resolve, 2000));
		
		button.textContent = originalText;
		button.style.minWidth = originalMinWidth;
	} finally {
		button.removeAttribute("data-clipboard-copying");
	}
}

document.addEventListener("input", e => {
	const target = e.target;
	
	if (target.tagName !== "INPUT" || target.getAttribute("type") !== "range") {
		return;
	}
	
	const valueRatio = (target.value - target.min) / (target.max - target.min);
	target.style.setProperty("--value-ratio", valueRatio);
}, { passive: true });
