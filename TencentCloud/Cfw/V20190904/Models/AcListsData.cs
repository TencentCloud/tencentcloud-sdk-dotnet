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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class AcListsData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 访问源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIp")]
        public string SourceIp{ get; set; }

        /// <summary>
        /// 访问目的
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetIp")]
        public string TargetIp{ get; set; }

        /// <summary>
        /// 协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public string Port{ get; set; }

        /// <summary>
        /// 策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Strategy")]
        public ulong? Strategy{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Detail")]
        public string Detail{ get; set; }

        /// <summary>
        /// 命中次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// 执行顺序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderIndex")]
        public ulong? OrderIndex{ get; set; }

        /// <summary>
        /// 告警规则id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogId")]
        public string LogId{ get; set; }

        /// <summary>
        /// 规则开关状态 1打开 0关闭
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 规则源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcType")]
        public long? SrcType{ get; set; }

        /// <summary>
        /// 规则目的类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstType")]
        public long? DstType{ get; set; }

        /// <summary>
        /// 规则唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// 规则有效性
        /// 1 有效
        /// 0 无效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Invalid")]
        public long? Invalid{ get; set; }

        /// <summary>
        /// 是否地域规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRegion")]
        public long? IsRegion{ get; set; }

        /// <summary>
        /// 云厂商代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudCode")]
        public string CloudCode{ get; set; }

        /// <summary>
        /// 自动化助手信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoTask")]
        public string AutoTask{ get; set; }

        /// <summary>
        /// 实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// 地域码信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionCode")]
        public string RegionCode{ get; set; }

        /// <summary>
        /// 国家代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Country")]
        public long? Country{ get; set; }

        /// <summary>
        /// 城市代码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public long? City{ get; set; }

        /// <summary>
        /// 国家名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegName1")]
        public string RegName1{ get; set; }

        /// <summary>
        /// 城市名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegName2")]
        public string RegName2{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "SourceIp", this.SourceIp);
            this.SetParamSimple(map, prefix + "TargetIp", this.TargetIp);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Strategy", this.Strategy);
            this.SetParamSimple(map, prefix + "Detail", this.Detail);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "OrderIndex", this.OrderIndex);
            this.SetParamSimple(map, prefix + "LogId", this.LogId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SrcType", this.SrcType);
            this.SetParamSimple(map, prefix + "DstType", this.DstType);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "Invalid", this.Invalid);
            this.SetParamSimple(map, prefix + "IsRegion", this.IsRegion);
            this.SetParamSimple(map, prefix + "CloudCode", this.CloudCode);
            this.SetParamSimple(map, prefix + "AutoTask", this.AutoTask);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "RegionCode", this.RegionCode);
            this.SetParamSimple(map, prefix + "Country", this.Country);
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamSimple(map, prefix + "RegName1", this.RegName1);
            this.SetParamSimple(map, prefix + "RegName2", this.RegName2);
        }
    }
}

