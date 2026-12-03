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

namespace TencentCloud.Cngw.V20230418.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class AIGWModifyAIQuotaResult : AbstractModel
    {
        
        /// <summary>
        /// <p>修改是否成功</p><p>枚举值：</p><ul><li>true： 修改成功</li><li>false： 修改失败</li></ul>
        /// </summary>
        [JsonProperty("Success")]
        public bool? Success{ get; set; }

        /// <summary>
        /// <p>Source字段是否发生修改</p><p>枚举值：</p><ul><li>true： Source字段发生修改</li><li>false： Source字段未发生修改</li></ul><p>ConsumerGroup 规则始终返回 false。</p>
        /// </summary>
        [JsonProperty("SourceChanged")]
        public bool? SourceChanged{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Success", this.Success);
            this.SetParamSimple(map, prefix + "SourceChanged", this.SourceChanged);
        }
    }
}

