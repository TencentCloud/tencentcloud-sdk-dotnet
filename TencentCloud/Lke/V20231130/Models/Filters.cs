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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class Filters : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 检索，用户问题或答案
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public string Query{ get; set; }

        /// <summary>
        /// 错误类型检索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reasons")]
        public string[] Reasons{ get; set; }

        /// <summary>
        /// 处理状态 0-待处理 1-已拒答 2-已忽略 3-已添加为新问答 4-已添加为相似问
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandlingStatuses")]
        public ulong?[] HandlingStatuses{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Query", this.Query);
            this.SetParamArraySimple(map, prefix + "Reasons.", this.Reasons);
            this.SetParamArraySimple(map, prefix + "HandlingStatuses.", this.HandlingStatuses);
        }
    }
}

