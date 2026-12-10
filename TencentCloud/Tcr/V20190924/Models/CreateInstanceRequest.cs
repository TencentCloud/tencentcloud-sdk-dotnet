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

namespace TencentCloud.Tcr.V20190924.Models
{
    using System.Collections.Generic;

    public class CreateInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>企业版实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryName")]
        public string RegistryName{ get; set; }

        /// <summary>
        /// <p>企业版实例类型（basic 基础版；standard 标准版；premium 高级版）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryType")]
        public string RegistryType{ get; set; }

        /// <summary>
        /// <p>云标签描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSpecification")]
        public TagSpecification TagSpecification{ get; set; }

        /// <summary>
        /// <p>实例计费类型，0表示按量计费，1表示预付费，默认为按量计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryChargeType")]
        public long? RegistryChargeType{ get; set; }

        /// <summary>
        /// <p>预付费自动续费标识和购买时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryChargePrepaid")]
        public RegistryChargePrepaid RegistryChargePrepaid{ get; set; }

        /// <summary>
        /// <p>是否同步TCR云标签至生成的COS Bucket</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncTag")]
        public bool? SyncTag{ get; set; }

        /// <summary>
        /// <p>是否开启Cos桶多AZ特性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCosMAZ")]
        public bool? EnableCosMAZ{ get; set; }

        /// <summary>
        /// <p>是否开启实例删除保护</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletionProtection")]
        public bool? DeletionProtection{ get; set; }

        /// <summary>
        /// <p>是否开启cos桶多版本控制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCosVersioning")]
        public bool? EnableCosVersioning{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RegistryName", this.RegistryName);
            this.SetParamSimple(map, prefix + "RegistryType", this.RegistryType);
            this.SetParamObj(map, prefix + "TagSpecification.", this.TagSpecification);
            this.SetParamSimple(map, prefix + "RegistryChargeType", this.RegistryChargeType);
            this.SetParamObj(map, prefix + "RegistryChargePrepaid.", this.RegistryChargePrepaid);
            this.SetParamSimple(map, prefix + "SyncTag", this.SyncTag);
            this.SetParamSimple(map, prefix + "EnableCosMAZ", this.EnableCosMAZ);
            this.SetParamSimple(map, prefix + "DeletionProtection", this.DeletionProtection);
            this.SetParamSimple(map, prefix + "EnableCosVersioning", this.EnableCosVersioning);
        }
    }
}

