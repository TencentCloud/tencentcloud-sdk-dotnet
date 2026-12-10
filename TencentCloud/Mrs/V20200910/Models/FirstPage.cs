/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class FirstPage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 出入院诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DischargeDiagnosis")]
        public DischargeDiagnosis[] DischargeDiagnosis{ get; set; }

        /// <summary>
        /// 病理诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathologicalDiagnosis")]
        public BlockInfo PathologicalDiagnosis{ get; set; }

        /// <summary>
        /// 临床诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClinicalDiagnosis")]
        public BlockInfo ClinicalDiagnosis{ get; set; }

        /// <summary>
        /// 受伤中毒的外部原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DamagePoi")]
        public BlockInfoV2 DamagePoi{ get; set; }

        /// <summary>
        /// 病案首页第二页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fp2NdItems")]
        public Fp2NdItem[] Fp2NdItems{ get; set; }

        /// <summary>
        /// 数据在原PDF文件中的第几页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public long? Page{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "DischargeDiagnosis.", this.DischargeDiagnosis);
            this.SetParamObj(map, prefix + "PathologicalDiagnosis.", this.PathologicalDiagnosis);
            this.SetParamObj(map, prefix + "ClinicalDiagnosis.", this.ClinicalDiagnosis);
            this.SetParamObj(map, prefix + "DamagePoi.", this.DamagePoi);
            this.SetParamArrayObj(map, prefix + "Fp2NdItems.", this.Fp2NdItems);
            this.SetParamSimple(map, prefix + "Page", this.Page);
        }
    }
}

