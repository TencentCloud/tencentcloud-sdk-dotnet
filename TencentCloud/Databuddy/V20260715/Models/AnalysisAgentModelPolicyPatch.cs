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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class AnalysisAgentModelPolicyPatch : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 必填：ListAgentModels 编辑视图返回的 PolicyRevision，初始为 0。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpectedRevision")]
        public string ExpectedRevision{ get; set; }

        /// <summary>
        /// 未传保留原默认（若本次禁用它则改为 Auto）；空串或 Auto 模型 ID 表示显式选择 Auto。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultModelId")]
        public string DefaultModelId{ get; set; }

        /// <summary>
        /// 只提交有变动的模型；未提交的模型配置不变。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Changes")]
        public AnalysisAgentModelChange[] Changes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ExpectedRevision", this.ExpectedRevision);
            this.SetParamSimple(map, prefix + "DefaultModelId", this.DefaultModelId);
            this.SetParamArrayObj(map, prefix + "Changes.", this.Changes);
        }
    }
}

