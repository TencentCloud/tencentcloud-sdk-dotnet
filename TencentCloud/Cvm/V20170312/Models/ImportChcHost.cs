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

    public class ImportChcHost : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务器设备序列号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SerialNumber")]
        public string SerialNumber{ get; set; }

        /// <summary>
        /// <p>服务器核心数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// <p>服务器内存大小</p><p>单位：GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// <p>服务器硬盘描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disk")]
        public string Disk{ get; set; }

        /// <summary>
        /// <p>服务器网卡带宽</p><p>枚举值：</p><ul><li>1G： 1Gbps</li><li>10G： 10Gbps</li><li>25G： 25Gbps</li><li>50G： 50Gbps</li><li>100G： 100Gbps</li><li>200G： 200Gbps</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkCardBandwidth")]
        public string NetworkCardBandwidth{ get; set; }

        /// <summary>
        /// <p>服务器硬件架构</p><p>枚举值：</p><ul><li>X86： x86 架构</li><li>ARM： ARM 架构</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Architecture")]
        public string Architecture{ get; set; }

        /// <summary>
        /// <p>服务器启动模式</p><p>枚举值：</p><ul><li>LEGACY： Legacy BIOS 启动方式</li><li>UEFI： UEFI 启动方式</li></ul><p>如 BIOS 中修改了启动模式，请调用 ModifyChcAttribute 接口进行修改</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BootMode")]
        public string BootMode{ get; set; }

        /// <summary>
        /// <p>服务器设备型号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// <p>服务器带外账号</p><p>无带外时传空字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BmcUser")]
        public string BmcUser{ get; set; }

        /// <summary>
        /// <p>服务器带外密码</p><p>无带外时传空字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SerialNumber", this.SerialNumber);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Disk", this.Disk);
            this.SetParamSimple(map, prefix + "NetworkCardBandwidth", this.NetworkCardBandwidth);
            this.SetParamSimple(map, prefix + "Architecture", this.Architecture);
            this.SetParamSimple(map, prefix + "BootMode", this.BootMode);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "BmcUser", this.BmcUser);
            this.SetParamSimple(map, prefix + "Password", this.Password);
        }
    }
}

