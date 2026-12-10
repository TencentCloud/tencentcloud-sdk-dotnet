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

namespace TencentCloud.Dataagent.V20250513.Models
{
    using System.Collections.Generic;

    public class ModifyKnowledgeBaseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>操作类型：Create，Update，Delete</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateType")]
        public string OperateType{ get; set; }

        /// <summary>
        /// <p>知识库id，update和delete时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeBaseId")]
        public string KnowledgeBaseId{ get; set; }

        /// <summary>
        /// <p>知识库名称，create和update时必填。只允许字母、数字、汉字、下划线</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeBaseName")]
        public string KnowledgeBaseName{ get; set; }

        /// <summary>
        /// <p>知识库描述，create和update时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeBaseDesc")]
        public string KnowledgeBaseDesc{ get; set; }

        /// <summary>
        /// <p>1仅自己使用，2指定用户，0全员</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseScope")]
        public long? UseScope{ get; set; }

        /// <summary>
        /// <p>可使用用户列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorityUins")]
        public string[] AuthorityUins{ get; set; }

        /// <summary>
        /// <p>知识库任务配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public KnowledgeTaskConfig Config{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "OperateType", this.OperateType);
            this.SetParamSimple(map, prefix + "KnowledgeBaseId", this.KnowledgeBaseId);
            this.SetParamSimple(map, prefix + "KnowledgeBaseName", this.KnowledgeBaseName);
            this.SetParamSimple(map, prefix + "KnowledgeBaseDesc", this.KnowledgeBaseDesc);
            this.SetParamSimple(map, prefix + "UseScope", this.UseScope);
            this.SetParamArraySimple(map, prefix + "AuthorityUins.", this.AuthorityUins);
            this.SetParamObj(map, prefix + "Config.", this.Config);
        }
    }
}

