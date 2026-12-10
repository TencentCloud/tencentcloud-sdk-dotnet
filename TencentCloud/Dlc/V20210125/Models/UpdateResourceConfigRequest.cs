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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class UpdateResourceConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源配置模板Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Head节点配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Head")]
        public HeadSpecDTO Head{ get; set; }

        /// <summary>
        /// Worker节点配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Worker")]
        public WorkerSpecDTO[] Worker{ get; set; }

        /// <summary>
        /// 模板类型(不传默认Ray)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "Head.", this.Head);
            this.SetParamArrayObj(map, prefix + "Worker.", this.Worker);
            this.SetParamSimple(map, prefix + "Type", this.Type);
        }
    }
}

