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

    public class SkillShare : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>审批ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalId")]
        public string ApprovalId{ get; set; }

        /// <summary>
        /// <p>共享后关联的新 skill_id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareSkillId")]
        public string ShareSkillId{ get; set; }

        /// <summary>
        /// <p>共享版本，如 1.0.0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareVersion")]
        public string ShareVersion{ get; set; }

        /// <summary>
        /// <p>共享版本ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareVersionId")]
        public string ShareVersionId{ get; set; }

        /// <summary>
        /// <p>原 skill_id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkillId")]
        public string SkillId{ get; set; }

        /// <summary>
        /// <p>共享状态</p><p>枚举值:<br>| uint | 描述 |<br>| --- | --- |<br>| 0 | 未共享 |<br>| 1 | 已共享 |<br>| 2 | 审批中 |</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>企业共享范围</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorpShareConfig")]
        public SkillCorpShareConfig CorpShareConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApprovalId", this.ApprovalId);
            this.SetParamSimple(map, prefix + "ShareSkillId", this.ShareSkillId);
            this.SetParamSimple(map, prefix + "ShareVersion", this.ShareVersion);
            this.SetParamSimple(map, prefix + "ShareVersionId", this.ShareVersionId);
            this.SetParamSimple(map, prefix + "SkillId", this.SkillId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "CorpShareConfig.", this.CorpShareConfig);
        }
    }
}

