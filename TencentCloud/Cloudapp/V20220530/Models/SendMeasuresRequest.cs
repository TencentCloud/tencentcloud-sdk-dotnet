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

namespace TencentCloud.Cloudapp.V20220530.Models
{
    using System.Collections.Generic;

    public class SendMeasuresRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>云应用实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudappId")]
        public string CloudappId{ get; set; }

        /// <summary>
        /// <p>用量推送时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportDate")]
        public string ReportDate{ get; set; }

        /// <summary>
        /// <p>用量明细列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DosageList")]
        public DosageData[] DosageList{ get; set; }

        /// <summary>
        /// <p>用量推送参数，取值为云应用商品后付费项定义的推量参数（ID）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DosageType")]
        public string DosageType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CloudappId", this.CloudappId);
            this.SetParamSimple(map, prefix + "ReportDate", this.ReportDate);
            this.SetParamArrayObj(map, prefix + "DosageList.", this.DosageList);
            this.SetParamSimple(map, prefix + "DosageType", this.DosageType);
        }
    }
}

