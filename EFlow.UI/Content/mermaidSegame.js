var chart;
var scriptText;
var optCounter = 1;
var conditionCounter = 1;
var ynCounter = 1;
var score = 0;
var selectedDiagram = "";
var selectedTag = "";
var selectedElement;
var operationList = new Array();
var code;
var diagramDraw = "";
var graphDefinition = "";

function operationControl(skey) {
    for (var i = 0; i < operationList.length; i++) {
        if (operationList[i].type == skey) {
            return false;
        }
    }
    return true;
}

function diagramdAdd() {

    var diagramType = document.getElementById("diagramType");
    var diagramText = document.getElementById("diagramText");
    var flowOperationList = document.getElementById("flowOperationList");

    //TODO: Sonra bak.
    // if (diagramText.value == undefined || diagramText.value == "")
    //     return alert("Açıklama alanı boş geçilemez.");

    if (diagramType.value == undefined || diagramType.value == "")
        return alert("İşlem tipi alanı boş geçilemez.");

    //Başlangıç seçmeden ilerlemesin
    if (operationList.length == 0 && diagramType.value != "start") {
        alert("Akış için öncelikle bir başlangıç eklemeniz gerekmektedir.");
        return;
    }

    //Birden fazla start işlemi olamaz..
    if (diagramType.value == "start")
        if (!operationControl(diagramType.value)) return alert("Birden fazla başlangıç akışı olamaz.");


    graphDefinition += '\na-->b';

    var cb = function (svgGraph) {
        //console.log(svgGraph)
    }
    mermaidAPI.render('canvas', graphDefinition, cb);
}

function diagramAddItem() {

    let isAnswerOperation = false;
    let isNextFlow = false;
    let isYesNoReturn = false;

    var diagramType = document.getElementById("diagramType");
    var diagramText = document.getElementById("diagramText");
    var flowOperationList = document.getElementById("flowOperationList");


    if (diagramType.value == undefined || diagramType.value == "")
        return alert("İşlem tipi alanı boş geçilemez.");

    //Başlangıç seçmeden ilerlemesin
    if (operationList.length == 0 && diagramType.value != "start") {
        alert("Akış için öncelikle bir başlangıç eklemeniz gerekmektedir.");
        return;
    }

    //Birden fazla start veya end işlemi olamaz.
    if (diagramType.value == "start" || diagramType.value == "end")
        if (!operationControl(diagramType.value)) return alert("Birden fazla başlangıç veya bitirme akışı olamaz.");

    if (operationList.length > 0 && (selectedTag == null || selectedTag == "" || selectedTag == undefined)) {
        return alert("Bağlantı kurulacak akışı seçmeniz gerekmektedir");
    }


    var flowModel = new Object();
    flowModel.text = diagramText.value;
    flowModel.type = diagramType.value;
    switch (diagramType.value) {
        case "start":
            flowModel.shortKey = "st";
            break;
        case "end":
            flowModel.shortKey = "ed";

            break;
        case "operation":
            flowModel.shortKey = "op" + optCounter;
            optCounter++;

            //code.innerHTML = code.value + selectedDiagram + "-->" + diagramText.value + "\r\n";


            code.innerHTML = code.value + selectedTag + "(" + selectedDiagram + ")" + "-->" + flowModel.shortKey + "(" + diagramText.value + ")" + "\r\n";

            break;
        case "return":


            break;
        case "condition":
            var sdt = document.getElementById("subDiagramType");
            switch (sdt.value) {
                case "question":
                    flowModel.shortKey = "cond" + conditionCounter;
                    flowModel.condType = document.getElementById("subDiagramType").value;
                    flowModel.YesList = new Array();
                    flowModel.NoList = new Array();
                    conditionCounter++;

                    //op1-- > cond1{ Şifre Doğru mu }
                    code.innerHTML = code.value + selectedTag + "(" + selectedDiagram + ")" + "-->" + flowModel.shortKey + "{" + diagramText.value + "}" + "\r\n";

                    break;
                case "yes":
                case "no":
                    if (selectedTag == undefined || selectedTag == null || selectedTag == "") {
                        return alert("Cevabın ekleneceği soruyu seçmeniz gerekmektedir.");
                    }

                    if (selectedTag.indexOf("cond") < 0) {
                        return alert("Soru seçmeniz gerekmektedir. ");
                    }
                    flowModel.shortKey = "yn" + ynCounter;
                    isAnswerOperation = true;
                    flowModel.type = "operation";

                    //C-- >| One | D[Laptop]
                    code.innerHTML = code.value + selectedTag + "-->|" + sdt.value + "| " + flowModel.shortKey + "(" + diagramText.value + ")" + "\r\n";

                    //for (let index = 0; index < operationList.length; index++) {
                    //    if (operationList[index].shortKey == selectedTag) {
                    //        if (sdt.value == "yes") {
                    //            flowModel.shortKey = "op" + optCounter;
                    //            flowModel.condType = sdt.value;
                    //            operationList[index].YesList.push(flowModel);
                    //            optCounter++;
                    //        }
                    //        else if (sdt.value == "no") {
                    //            flowModel.shortKey = "op" + optCounter;
                    //            flowModel.condType = sdt.value;
                    //            operationList[index].NoList.push(flowModel);
                    //            optCounter++;
                    //        }
                    //    }
                    //}
                    ynCounter++;
                    break;
                case "yesreturn":
                case "noreturn":

                    var strName = sdt.value == "yesreturn" ? "yes" : "no";

                    code.innerHTML = code.value + selectedTag + "-->|" + strName + "|" + flowOperationList.value + "\r\n";

                    break;

                default:
                    break;
            }
            break;
    }


    var colorPallet = document.getElementById("colorControl");
    code.innerHTML = code.value + "\r\n";
    code.innerHTML = code.value + " style " + flowModel.shortKey + " fill:" + colorPallet.value +",stroke:#fff,stroke-width:1px; \r\n";
    //style op2 

    console.log(code.value);
    if (operationList.length > 0) {
        var cb = function (svgGraph) {
            console.log(svgGraph)
        }
        mermaidAPI.render('canvas', code.value, cb);
    }

    if (!isAnswerOperation && !isNextFlow && !isYesNoReturn) {
        operationList.push(flowModel);

        var elementOperation = document.getElementById("operation");

        var opt = document.createElement('li');
        opt.appendChild(document.createTextNode(flowModel.text));
        opt.setAttribute("tag", flowModel.shortKey);
        opt.setAttribute("class", "flowlist");
        opt.setAttribute("id", "li_" + flowModel.shortKey);
        //opt.value = flowModel.shortKey;

        elementOperation.appendChild(opt);
    }
    else {

        if (isYesNoReturn) {
            var elementOperation = document.getElementById("operation");
            var sdt = document.getElementById("subDiagramType");
            var statu = sdt.value == "yesreturn" ? "(olumlu)" : "(olumsuz)";

            var opt = document.createElement('li');
            opt.appendChild(document.createTextNode(flowOperationList.selectedOptions[0].innerText + " Geri Dön " + statu));
            opt.setAttribute("tag", flowModel.shortKey);
            opt.setAttribute("class", "flowlist");
            opt.setAttribute("style", "margin-left: 15px;font-style: italic;");
            opt.setAttribute("id", "li_" + flowModel.shortKey);
            //opt.value = flowModel.shortKey;

            elementOperation.appendChild(opt);

        } else {
            if (!isNextFlow) {
                var elementOperation = document.getElementById("operation");

                var opt = document.createElement('li');
                opt.appendChild(document.createTextNode(flowModel.text));
                opt.setAttribute("tag", flowModel.shortKey);
                opt.setAttribute("class", "flowlist");
                opt.setAttribute("style", "margin-left: 15px;font-style: italic;");
                opt.setAttribute("id", "li_" + flowModel.shortKey);
                //opt.value = flowModel.shortKey;

                elementOperation.appendChild(opt);
            }
        }


    }


    //console.log(operationList);
    if (isNextFlow && selectedElement != undefined) {
        let returnTextMessage = "";
        if (diagramType.value == "end") {
            returnTextMessage = diagramText.value;
        } else returnTextMessage = flowOperationList.selectedOptions[0].innerText;
        document.getElementById(selectedElement).innerText = document.getElementById(selectedElement).innerText + "->(" + returnTextMessage + ")";
    }
    diagramText.value = "";

    $('ol.operationContainer li').removeClass('active');

    selectedDiagram = "";
    selectedTag = "";
    selectedElement = "";


    registerFlowListClick();

}



function registerFlowListClick() {
    $(".flowlist").click(function () {
        $('ol.operationContainer li').removeClass('active');
        $(this).addClass('active');
        selectedDiagram = $(this).text();
        selectedTag = $(this)[0].getAttribute("tag");
        selectedElement = $(this)[0].getAttribute("id");
    })
}

function GetTextDiagram() {
    var shortKey = null;
    var diagramType = document.getElementById("diagramType");
    var subDiagramType = document.getElementById("subDiagramType");
    var diagramText = document.getElementById("diagramText");

    if (diagramType.value == "return" || subDiagramType.value == "yesreturn" || subDiagramType.value == "noreturn") {
        shortKey = document.getElementById("flowOperationList").value;
    }

    if (shortKey == null) {
        return alert("Hata!");
    }

    var result = null;
    for (let index = 0; index < operationList.length; index++) {
        if (operationList[index].shortKey == shortKey) {
            result = operationList[index];
            break;
        }
    }
    return result;
}

function diagramClear() {
    if (chart) {
        chart.clean();
    }
    if (operationList.length > 0) {
        operationList = new Array();
    }

    var elementOperation = document.getElementById("operation");
    if (elementOperation) {
        elementOperation.innerHTML = "";
    }
}

function flowChartSetDefination() {
    for (var i = 0; i < operationList.length; i++) {
        code.innerHTML = code.value + operationList[i].shortKey + "=>" + operationList[i].type + ": " + operationList[i].text + "\r\n";

        if (operationList[i].YesList) {
            for (let index = 0; index < operationList[i].YesList.length; index++) {
                let cdefined = operationList[i].YesList[index];
                code.innerHTML = code.value + cdefined.shortKey + "=>" + cdefined.type + ": " + cdefined.text + "\r\n";

                if (cdefined.NextFlow && cdefined.NextFlow.shortKey == "ed") {
                    code.innerHTML = code.value + cdefined.NextFlow.shortKey + "=>" + cdefined.NextFlow.type + ": " + cdefined.NextFlow.text + "\r\n";
                }

            }
        }
        if (operationList[i].NoList) {
            for (let index = 0; index < operationList[i].NoList.length; index++) {
                let ncdefined = operationList[i].NoList[index];
                code.innerHTML = code.value + ncdefined.shortKey + "=>" + ncdefined.type + ": " + ncdefined.text + "\r\n";
                if (ncdefined.NextFlow && ncdefined.NextFlow.shortKey == "ed") {
                    code.innerHTML = code.value + ncdefined.NextFlow.shortKey + "=>" + ncdefined.NextFlow.type + ": " + ncdefined.NextFlow.text + "\r\n";
                }
            }
        }

        if (operationList[i].NextFlow && operationList[i].NextFlow.shortKey == "ed") {
            code.innerHTML = code.value + operationList[i].NextFlow.shortKey + "=>" + operationList[i].NextFlow.type + ": " + operationList[i].NextFlow.text + "\r\n";
        }
    }
}

function flowChartDrawDefination() {
    for (var i = 0; i < operationList.length; i++) {
        var currentOperation = operationList[i];
        switch (currentOperation.type) {
            case "start":
                diagramDraw = diagramDraw + currentOperation.shortKey + "->";
                break;
            case "end":
                diagramDraw = diagramDraw + currentOperation.shortKey;
                break;
            case "operation":
                diagramDraw = diagramDraw + currentOperation.shortKey + "(right)->";
                if (currentOperation.NextFlow) {
                    diagramDraw = diagramDraw + currentOperation.NextFlow.shortKey + "(left)";
                }
                break;
            case "condition":
                diagramDraw = diagramDraw + currentOperation.shortKey + " \r\n";
                if (currentOperation.condType != undefined && currentOperation.condType == "question") {

                    if (currentOperation.YesList) {
                        diagramDraw = diagramDraw + currentOperation.shortKey + "(yes)"

                        for (let index = 0; index < currentOperation.YesList.length; index++) {
                            diagramDraw = diagramDraw + "->" + currentOperation.YesList[index].shortKey;
                            if (currentOperation.YesList[index].NextFlow) {
                                diagramDraw = diagramDraw + "->" + currentOperation.YesList[index].NextFlow.shortKey;
                            }
                        }

                    }

                    diagramDraw = diagramDraw + "\r\n";

                    if (currentOperation.NoList) {
                        diagramDraw = diagramDraw + currentOperation.shortKey + "(no)";

                        for (var counter = 0; counter < currentOperation.NoList.length; counter++) {
                            diagramDraw = diagramDraw + "->" + currentOperation.NoList[counter].shortKey + "(right)";
                            if (currentOperation.NoList[counter].NextFlow) {
                                diagramDraw = diagramDraw + "->" + currentOperation.NoList[counter].NextFlow.shortKey;
                            }
                        }
                    }

                    if (currentOperation.YesReturn) {

                        diagramDraw = diagramDraw + "->" + currentOperation.YesReturn.shortKey;
                    }

                    if (currentOperation.NoReturn) {

                        diagramDraw = diagramDraw + "->" + currentOperation.NoReturn.shortKey;
                    }

                }

                break;
                // case "return":
                //      diagramDraw = diagramDraw + currentOperation.NextFlow.shortKey + "->";
                break;
            default:
        }
    }
}





function runEffect(effectStyle) {
    var options = {};
    $("#effect").effect(effectStyle, options, 500, callback);
};

function callback() {
    setTimeout(function () {
        $("#effect").removeAttr("style").hide().fadeIn();
    }, 1000);
};


function gameClick() {
    if (selectedDiagram == "") {
        alert("Eşleştirme oyununun başlayabilmesi için İş Akışı alanından seçim yapmanız gerekmektedir.")
        return;
    }

    var selectedDiagramEdit = selectedDiagram.replace(" ", "");

    for (let index = 0; index < 5; index++) {
        selectedDiagramEdit = selectedDiagramEdit.replace(" ", "");
    }
    var hiddenTextValue = $(this)[0].getAttribute("hiddenText");
    if (hiddenTextValue == undefined || hiddenTextValue == null) return;

    if (selectedDiagramEdit == hiddenTextValue) {
        score += 10;
        ScoreUpdate();

        $.notify({
            title: "Başarılı!",
            message: "+10 puan kazandın. Tebrikler!",
            icon: 'fa fa-check'
        }, {
            type: "success"
        });
        //runEffect("pulsate"); //Başarılı efekti

        //$("#scoreDiv").animate({
        //    color: "green",
        //    fontSize: 35
        //});
        //setTimeout(() => {
        //    $("#scoreDiv").animate({
        //        color: "black",
        //        fontSize: 25

        //    });
        //}, 1000);
    } else {
        score -= 10;
        ScoreUpdate();
        $.notify({
            title: "Başarısız!",
            message: "-10 puan düşürüldü. Haydi bir daha deneyelim!",
            icon: 'fa fa-check'
        }, {
            type: "info"
        });
        //$("#scoreDiv").animate({
        //    color: "red",
        //    fontSize: 35
        //});
        //setTimeout(() => {
        //    $("#scoreDiv").animate({
        //        color: "black",
        //        fontSize: 25
        //    });
        //}, 1000);
        //runEffect("shake"); //Hatalı efekti vererek sallar.
    }

    
}

function ScoreUpdate() {
    var scoreElement = document.getElementById("score");
    scoreElement.innerText = score;
}




//Sayfa yüklenmesi tamamlandığında
$(document).ready(function () {
    graphDefinition = 'graph TB \\n';

    code = document.getElementById("code");
    code.innerHTML = "graph TB \r\n";
  
    function flowOperationLoad() {

        var flowOperationList = document.getElementById("flowOperationList");

        var removeElementList = new Array();
        for (let cindex = 0; cindex < flowOperationList.children.length; cindex++) {
            removeElementList.push(flowOperationList.children[cindex]);

        }
        for (let rindex = 0; rindex < removeElementList.length; rindex++) {
            flowOperationList.removeChild(removeElementList[rindex]);
        }



        for (let i = 0; i < operationList.length; i++) {
            if (operationList[i].shortKey == "st") continue;
            var opt = document.createElement('option');
            console.log(operationList[i]);
            opt.appendChild(document.createTextNode(operationList[i].text));
            opt.setAttribute("value", operationList[i].shortKey);
            opt.setAttribute("type", operationList[i].type);
            flowOperationList.appendChild(opt);
        }
    }

    $("#diagramType").change(
        function () {
            switch ($(this)[0].value) {
                case "condition":
                    document.getElementById("subDiagramDiv").style.display = "block";
                    document.getElementById("diagramTextDiv").style.display = "block";
                    document.getElementById("flowOperationListDiv").style.display = "none";
                    break;
                case "return":
                    flowOperationLoad();
                    document.getElementById("diagramTextDiv").style.display = "none";
                    document.getElementById("flowOperationListDiv").style.display = "block";
                    break;
                default:
                    document.getElementById("subDiagramDiv").style.display = "none";
                    document.getElementById("diagramTextDiv").style.display = "block";
                    document.getElementById("flowOperationListDiv").style.display = "none";
                    break;
            }
        }
    );


    $("#subDiagramType").change(
        function () {
            switch ($(this)[0].value) {
                case "yesreturn":
                case "noreturn":
                    flowOperationLoad();
                    document.getElementById("diagramTextDiv").style.display = "none";
                    document.getElementById("flowOperationListDiv").style.display = "block";
                    break;
                default:
                    document.getElementById("diagramTextDiv").style.display = "block";
                    document.getElementById("flowOperationListDiv").style.display = "none";
                    break;
            }
        }
    );

    //Oyun başlama - bitirme....
    $("#startGame").click(
        function () {
            document.getElementById("run").style.display = "none";
            document.getElementById("startGame").style.display = "none";
            document.getElementById("endGame").style.display = "block";
            document.getElementById("flowFormControl").style.display = "none";
            document.getElementById("scoreDiv").style.display = "block";
            document.getElementById("btnReload").style.display = "block";

            for (let index = 0; index < document.getElementsByClassName("node").length; index++) {
                var currentFlowElement = document.getElementsByClassName("node")[index];
                currentFlowElement.setAttribute("hiddenText", currentFlowElement.textContent);
                currentFlowElement.childNodes[1].childNodes[0].childNodes[0].textContent = "???";
                currentFlowElement.addEventListener('click', gameClick, false);
            }
        }
    );

    $("#endGame").click(
        function () {
            document.getElementById("run").style.display = "none";
            document.getElementById("startGame").style.display = "block";
            document.getElementById("endGame").style.display = "none";

            document.getElementById("flowFormControl").style.display = "block";
            document.getElementById("btnReload").style.display = "block";

            document.getElementById("scoreDiv").style.display = "none";

            for (let index = 0; index < document.getElementsByClassName("node").length; index++) {
                var currentFlowElement = document.getElementsByClassName("node")[index];
                currentFlowElement.childNodes[1].childNodes[0].childNodes[0].textContent = currentFlowElement.getAttribute("hiddenText");
                currentFlowElement.removeEventListener('click', gameClick, false);
            }
        }
    );
});


//graph TB 

//dummy_starting_point(("Start"))-->op1; style dummy_starting_point fill:#f36,stroke:#333,stroke-width:2px;;op1(Kullanıcı Girişi)

//op1(Kullanıcı Girişi)-->op2(SMS Doğrulama)
//op2(SMS Doğrulama)-->cond1; cond1{test}
//cond1-->|Selam gardaşşşım| yn1(tst1)
//cond1-->|cağnummmm| yn1(tst2)

//style op2 fill:#f96,stroke:#333,stroke-width:6px;
//style cond1 fill:#f126,stroke:#23,stroke-width:2px;