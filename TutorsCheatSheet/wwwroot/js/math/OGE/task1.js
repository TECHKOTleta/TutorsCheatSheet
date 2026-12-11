function changeTable(templateName){
    const template = document.getElementById(templateName);
    const tableDiv = document.getElementById('table_container');

    tableDiv.replaceChildren(template.content.cloneNode(true));
}