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

namespace TencentCloud.Trp.V20210515.Models
{
    using System.Collections.Generic;

    public class DescribeFlavorKingCycleBrandImportantProvinceUserAnalysisRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>企业ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpId")]
        public ulong? CorpId{ get; set; }

        /// <summary>
        /// <p>日期类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TypeDate")]
        public string TypeDate{ get; set; }

        /// <summary>
        /// <p>溯源ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryDate")]
        public string QueryDate{ get; set; }

        /// <summary>
        /// <p>省份</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProvinceList")]
        public string[] ProvinceList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CorpId", this.CorpId);
            this.SetParamSimple(map, prefix + "TypeDate", this.TypeDate);
            this.SetParamSimple(map, prefix + "QueryDate", this.QueryDate);
            this.SetParamArraySimple(map, prefix + "ProvinceList.", this.ProvinceList);
        }
    }
}

