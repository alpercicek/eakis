using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFlow.Domain.Definations.Diagram
{
    public enum DiagramType : short
    {
        [Display(Name = "İş Akışı")]
        FlowChart = 1,
        [Display(Name = "Sıra Diyagramı")]
        SequenceDiagram,
        [Display(Name = "Sınıf Diyagramı")]
        ClassDiagram,
        [Display(Name = "Durum Diyagramı")]
        StateDiagram,
        [Display(Name = "Gantt Şeması")]
        Gantt,
        [Display(Name = "Pasta Grafikler")]
        PieChart
    }
}
