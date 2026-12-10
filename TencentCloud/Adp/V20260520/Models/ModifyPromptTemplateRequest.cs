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

    public class ModifyPromptTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>空间ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceId")]
        public string SpaceId{ get; set; }

        /// <summary>
        /// <p>提示词模板ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromptTemplateId")]
        public string PromptTemplateId{ get; set; }

        /// <summary>
        /// <p>要更新的字段掩码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateMask")]
        public FieldMask UpdateMask{ get; set; }

        /// <summary>
        /// <p>提示词规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Spec")]
        public PromptTemplateSpec Spec{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpaceId", this.SpaceId);
            this.SetParamSimple(map, prefix + "PromptTemplateId", this.PromptTemplateId);
            this.SetParamObj(map, prefix + "UpdateMask.", this.UpdateMask);
            this.SetParamObj(map, prefix + "Spec.", this.Spec);
        }
    }
}

