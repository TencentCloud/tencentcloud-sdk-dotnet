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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CFGRiskClassifyTrendItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>处置分类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Classify")]
        public string Classify{ get; set; }

        /// <summary>
        /// <p>分类名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassifyName")]
        public string ClassifyName{ get; set; }

        /// <summary>
        /// <p>趋势统计项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrendList")]
        public CFGRiskTrendPoint[] TrendList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Classify", this.Classify);
            this.SetParamSimple(map, prefix + "ClassifyName", this.ClassifyName);
            this.SetParamArrayObj(map, prefix + "TrendList.", this.TrendList);
        }
    }
}

