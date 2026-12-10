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

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class AnswerInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 答案（按照位表示是否选择，如0x1表示选择A，0x11表示选择AB）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Answer")]
        public ulong? Answer{ get; set; }

        /// <summary>
        /// 答题用时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostTime")]
        public ulong? CostTime{ get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 答案是否正确（1正确0错误）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCorrect")]
        public ulong? IsCorrect{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Answer", this.Answer);
            this.SetParamSimple(map, prefix + "CostTime", this.CostTime);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "IsCorrect", this.IsCorrect);
        }
    }
}

