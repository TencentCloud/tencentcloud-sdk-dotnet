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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class TierItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>该分层下的模型显示名称列表。</p><p>至少包含一个模型，模型名称必须是已关联到该模型路由实例的模型。同一分层内不允许重复模型名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public string[] Models{ get; set; }

        /// <summary>
        /// <p>Tier 标识。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TierName")]
        public string TierName{ get; set; }

        /// <summary>
        /// <p>该 tier 的语义描述，作为 Jev 分类的依据。语义路由的非 default tier 必填；default tier 禁止传；</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TierDescription")]
        public string TierDescription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Models.", this.Models);
            this.SetParamSimple(map, prefix + "TierName", this.TierName);
            this.SetParamSimple(map, prefix + "TierDescription", this.TierDescription);
        }
    }
}

