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

    public class GynaecologyBaseItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 外阴
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vulva")]
        public GynaecologyVulva Vulva{ get; set; }

        /// <summary>
        /// 阴道
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vagina")]
        public GynaecologyVagina Vagina{ get; set; }

        /// <summary>
        /// 子宫颈
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cervix")]
        public GynaecologyCervix Cervix{ get; set; }

        /// <summary>
        /// 子宫
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uterus")]
        public GynaecologyUterus Uterus{ get; set; }

        /// <summary>
        /// 子宫附件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Adnexal")]
        public GynaecologyAdnexal Adnexal{ get; set; }

        /// <summary>
        /// 盆腔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PelvicCavity")]
        public GynaecologyPelvicCavity PelvicCavity{ get; set; }

        /// <summary>
        /// 妇科其他
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Others")]
        public KeyValueItem[] Others{ get; set; }

        /// <summary>
        /// 月经史
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MenstrualHistory")]
        public GynaecologyMenstrualHistory MenstrualHistory{ get; set; }

        /// <summary>
        /// 小结
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BriefSummary")]
        public GynaecologyBriefSummary BriefSummary{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Vulva.", this.Vulva);
            this.SetParamObj(map, prefix + "Vagina.", this.Vagina);
            this.SetParamObj(map, prefix + "Cervix.", this.Cervix);
            this.SetParamObj(map, prefix + "Uterus.", this.Uterus);
            this.SetParamObj(map, prefix + "Adnexal.", this.Adnexal);
            this.SetParamObj(map, prefix + "PelvicCavity.", this.PelvicCavity);
            this.SetParamArrayObj(map, prefix + "Others.", this.Others);
            this.SetParamObj(map, prefix + "MenstrualHistory.", this.MenstrualHistory);
            this.SetParamObj(map, prefix + "BriefSummary.", this.BriefSummary);
        }
    }
}

