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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class CheckLabelRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>所属知识库 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbId")]
        public string KbId{ get; set; }

        /// <summary>
        /// <p>待校验的标准词列表（数量：1~100）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TermList")]
        public string[] TermList{ get; set; }

        /// <summary>
        /// <p>标签 ID（在指定标签下校验标准词唯一性）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelId")]
        public string LabelId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KbId", this.KbId);
            this.SetParamArraySimple(map, prefix + "TermList.", this.TermList);
            this.SetParamSimple(map, prefix + "LabelId", this.LabelId);
        }
    }
}

