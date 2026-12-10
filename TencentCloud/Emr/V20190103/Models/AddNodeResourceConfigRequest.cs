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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class AddNodeResourceConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群实例Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>节点类型 CORE TASK ROUTER</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>资源详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConfig")]
        public Resource ResourceConfig{ get; set; }

        /// <summary>
        /// <p>付费模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// <p>是否默认配置,DEFAULT,BACKUP,不填默认不是默认配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public string IsDefault{ get; set; }

        /// <summary>
        /// <p>地域ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// <p>添加多个规格时，第1个规格详情在ResourceConfig参数，第2-n个在MultipleResourceConfig参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultipleResourceConfig")]
        public Resource[] MultipleResourceConfig{ get; set; }

        /// <summary>
        /// <p>类型为ComputeResource和EMR以及默认，默认为EMR</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceBaseType")]
        public string ResourceBaseType{ get; set; }

        /// <summary>
        /// <p>计算资源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceId")]
        public string ComputeResourceId{ get; set; }

        /// <summary>
        /// <p>硬件类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HardwareResourceType")]
        public string HardwareResourceType{ get; set; }

        /// <summary>
        /// <p>EMR资源节点类型</p><p>枚举值：</p><ul><li>common： 普通节点</li><li>native： 原生节点</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamObj(map, prefix + "ResourceConfig.", this.ResourceConfig);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamArrayObj(map, prefix + "MultipleResourceConfig.", this.MultipleResourceConfig);
            this.SetParamSimple(map, prefix + "ResourceBaseType", this.ResourceBaseType);
            this.SetParamSimple(map, prefix + "ComputeResourceId", this.ComputeResourceId);
            this.SetParamSimple(map, prefix + "HardwareResourceType", this.HardwareResourceType);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
        }
    }
}

