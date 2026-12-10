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

namespace TencentCloud.Cvm.V20170312.Models
{
    using System.Collections.Generic;

    public class HostItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 专用宿主机实例所在的位置。通过该参数可以指定实例所属可用区，所属项目等属性。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Placement")]
        public Placement Placement{ get; set; }

        /// <summary>
        /// 专用宿主机实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostId")]
        public string HostId{ get; set; }

        /// <summary>
        /// 专用宿主机实例类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostType")]
        public string HostType{ get; set; }

        /// <summary>
        /// 专用宿主机实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// 专用宿主机实例付费模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostChargeType")]
        public string HostChargeType{ get; set; }

        /// <summary>
        /// 专用宿主机实例自动续费标记
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public string RenewFlag{ get; set; }

        /// <summary>
        /// 专用宿主机实例创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 专用宿主机实例过期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiredTime")]
        public string ExpiredTime{ get; set; }

        /// <summary>
        /// 专用宿主机实例上已创建云子机的实例id列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// 专用宿主机实例状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostState")]
        public string HostState{ get; set; }

        /// <summary>
        /// 专用宿主机实例IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIp")]
        public string HostIp{ get; set; }

        /// <summary>
        /// 专用宿主机实例资源信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostResource")]
        public HostResource HostResource{ get; set; }

        /// <summary>
        /// 专用宿主机所属的围笼ID。该字段仅对金融专区围笼内的专用宿主机有效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CageId")]
        public string CageId{ get; set; }

        /// <summary>
        /// 专用宿主机关联的标签列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Placement.", this.Placement);
            this.SetParamSimple(map, prefix + "HostId", this.HostId);
            this.SetParamSimple(map, prefix + "HostType", this.HostType);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "HostChargeType", this.HostChargeType);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ExpiredTime", this.ExpiredTime);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamSimple(map, prefix + "HostState", this.HostState);
            this.SetParamSimple(map, prefix + "HostIp", this.HostIp);
            this.SetParamObj(map, prefix + "HostResource.", this.HostResource);
            this.SetParamSimple(map, prefix + "CageId", this.CageId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

