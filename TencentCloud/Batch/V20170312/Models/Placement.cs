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

namespace TencentCloud.Batch.V20170312.Models
{
    using System.Collections.Generic;

    public class Placement : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例所属的可用区名称。该参数可以通过调用  <a href="https://cloud.tencent.com/document/product/213/15707">DescribeZones</a> 的返回值中的Zone字段来获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>实例所属项目ID。该参数可以通过调用 <a href="https://cloud.tencent.com/document/api/651/78725">DescribeProject</a> 的返回值中的 <code>ProjectId</code> 字段来获取。默认取值0，表示默认项目。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// <p>实例所属的专用宿主机ID列表，仅用于入参。如果您有购买专用宿主机并且指定了该参数，则您购买的实例就会随机的部署在这些专用宿主机上。该参数可以通过调用 <a href="https://cloud.tencent.com/document/api/213/16474">DescribeHosts</a> 的返回值中的 <code>HostId</code> 字段来获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIds")]
        public string[] HostIds{ get; set; }

        /// <summary>
        /// <p>实例所属的专用宿主机ID，仅用于出参。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostId")]
        public string HostId{ get; set; }

        /// <summary>
        /// <p>专有资源预扣策略。</p><p>枚举值：</p><ul><li>ResourcePool： 实例资源池</li><li>PreparedInstance： 预扣包</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DedicatedResourcePackTenancy")]
        public string DedicatedResourcePackTenancy{ get; set; }

        /// <summary>
        /// <p>专有预扣资源ID列表。形如：rpp-7eumgm3l。通过指定专有预扣资源创建实例时，必须同时指定匹配的DedicatedResourcePackTenancy。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DedicatedResourcePackIds")]
        public string[] DedicatedResourcePackIds{ get; set; }

        /// <summary>
        /// <p>实例所属的实例资源池机架ID，仅用于出参。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RackId")]
        public string RackId{ get; set; }

        /// <summary>
        /// <p>专有预扣资源池实例所在的物理机ID列表。</p><p>参数格式：形如：pm-6prezzv7。</p><p>入参限制：通过指定专有预扣资源池创建实例时，必须同时指定匹配的DedicatedResourcePackTenancy。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhysicalMachineIds")]
        public string[] PhysicalMachineIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamArraySimple(map, prefix + "HostIds.", this.HostIds);
            this.SetParamSimple(map, prefix + "HostId", this.HostId);
            this.SetParamSimple(map, prefix + "DedicatedResourcePackTenancy", this.DedicatedResourcePackTenancy);
            this.SetParamArraySimple(map, prefix + "DedicatedResourcePackIds.", this.DedicatedResourcePackIds);
            this.SetParamSimple(map, prefix + "RackId", this.RackId);
            this.SetParamArraySimple(map, prefix + "PhysicalMachineIds.", this.PhysicalMachineIds);
        }
    }
}

