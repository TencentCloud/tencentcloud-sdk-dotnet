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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class CreateDatahubTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>任务名称,只能以字母起始,允许包含字母、数字、- 、.  、 下划线且长度不超过64 (、为分割符号规则不包含)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>任务类型，SOURCE数据接入，SINK数据流出</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// <p>数据源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceResource")]
        public DatahubResource SourceResource{ get; set; }

        /// <summary>
        /// <p>数据目标</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetResource")]
        public DatahubResource TargetResource{ get; set; }

        /// <summary>
        /// <p>数据处理规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransformParam")]
        public TransformParam TransformParam{ get; set; }

        /// <summary>
        /// <p>实例连接参数【已废弃】</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateLinkParam")]
        [System.Obsolete]
        public PrivateLinkParam PrivateLinkParam{ get; set; }

        /// <summary>
        /// <p>选择所要绑定的SchemaId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaId")]
        public string SchemaId{ get; set; }

        /// <summary>
        /// <p>数据处理规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransformsParam")]
        public TransformsParam TransformsParam{ get; set; }

        /// <summary>
        /// <p>任务Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>任务描述信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamObj(map, prefix + "SourceResource.", this.SourceResource);
            this.SetParamObj(map, prefix + "TargetResource.", this.TargetResource);
            this.SetParamObj(map, prefix + "TransformParam.", this.TransformParam);
            this.SetParamObj(map, prefix + "PrivateLinkParam.", this.PrivateLinkParam);
            this.SetParamSimple(map, prefix + "SchemaId", this.SchemaId);
            this.SetParamObj(map, prefix + "TransformsParam.", this.TransformsParam);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

