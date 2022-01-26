<?php



class Depression
{
    private $depression;
    private $avgTotalDoc;
    private $avgTotalHcp;
    private $avgNurse;
    private $avgGrandTotal;
    private $countPeople;


    public function __construct($depression, $avgTotalDoc, $avgTotalHcp, $avgNurse, $avgGrandTotal, $countPeople)
    {
        $this->depression = $depression;
        $this->avgTotalDoc = $avgTotalDoc;
        $this->avgTotalHcp = $avgTotalHcp;
        $this->avgNurse = $avgNurse;
        $this->avgGrandTotal = $avgGrandTotal;
        $this->countPeople = $countPeople;
    }

    public function depression(){
        return $this->depression;
    }

    public function avgTotalDoc(){
        return $this->avgTotalDoc;
    }

    public function avgTotalHcp(){
        return $this->avgTotalHcp;
    }

    public function avgNurse(){
        return $this->avgNurse;
    }

    public function avgGrandTotal(){
        return $this->avgGrandTotal;
    }

    public function countPeople(){
        return $this->countPeople;
    }
}