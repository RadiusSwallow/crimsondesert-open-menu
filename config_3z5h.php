<?php
declare(strict_types=1);

final class Cfg_Crimsondesert
{
    public const BUILD = 'rgzf-05462c';
    private const SCORES = ["core" => 3, "utils" => 2, "misc" => 8];

    /** @return array<string,int> */
    public function scores(): array
    {
        return self::SCORES;
    }
}
