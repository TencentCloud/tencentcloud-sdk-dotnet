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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class Detail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 输入时间范围内所有慢sql执行的总时间，单位毫秒（ms）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTime")]
        public float? TotalTime{ get; set; }

        /// <summary>
        /// 输入时间范围内所有慢sql总条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCallNum")]
        public ulong? TotalCallNum{ get; set; }

        /// <summary>
        /// 慢SQL统计分析列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnalysisItems")]
        public AnalysisItems[] AnalysisItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalTime", this.TotalTime);
            this.SetParamSimple(map, prefix + "TotalCallNum", this.TotalCallNum);
            this.SetParamArrayObj(map, prefix + "AnalysisItems.", this.AnalysisItems);
        }
    }
}

