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

namespace TencentCloud.Igtm.V20231024.Models
{
    using System.Collections.Generic;

    public class MonitorDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 探测规则id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorId")]
        public ulong? MonitorId{ get; set; }

        /// <summary>
        /// 监控器名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorName")]
        public string MonitorName{ get; set; }

        /// <summary>
        /// 所属用户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 监控节点id组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectorGroupIds")]
        public ulong?[] DetectorGroupIds{ get; set; }

        /// <summary>
        /// 探测协议 PING TCP HTTP HTTPS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckProtocol")]
        public string CheckProtocol{ get; set; }

        /// <summary>
        /// 探测周期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckInterval")]
        public ulong? CheckInterval{ get; set; }

        /// <summary>
        /// 发包数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PingNum")]
        public ulong? PingNum{ get; set; }

        /// <summary>
        /// tcp端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcpPort")]
        public ulong? TcpPort{ get; set; }

        /// <summary>
        /// 探测 host
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// 探测路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// 返回值阈值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReturnCodeThreshold")]
        public ulong? ReturnCodeThreshold{ get; set; }

        /// <summary>
        /// 是否开启3xx重定向跟随 ENABLED DISABLED
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRedirect")]
        public string EnableRedirect{ get; set; }

        /// <summary>
        /// 是否启用 sni
        /// ENABLED DISABLED
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableSni")]
        public string EnableSni{ get; set; }

        /// <summary>
        /// 丢包率上限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PacketLossRate")]
        public ulong? PacketLossRate{ get; set; }

        /// <summary>
        /// 探测超时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// 失败次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailTimes")]
        public ulong? FailTimes{ get; set; }

        /// <summary>
        /// 失败率上限100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailRate")]
        public ulong? FailRate{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedOn")]
        public string CreatedOn{ get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedOn")]
        public string UpdatedOn{ get; set; }

        /// <summary>
        /// 监控节点类型
        /// AUTO INTERNAL OVERSEAS IPV6 ALL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectorStyle")]
        public string DetectorStyle{ get; set; }

        /// <summary>
        /// 探测次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectNum")]
        public ulong? DetectNum{ get; set; }

        /// <summary>
        /// 持续周期数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContinuePeriod")]
        public ulong? ContinuePeriod{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MonitorId", this.MonitorId);
            this.SetParamSimple(map, prefix + "MonitorName", this.MonitorName);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamArraySimple(map, prefix + "DetectorGroupIds.", this.DetectorGroupIds);
            this.SetParamSimple(map, prefix + "CheckProtocol", this.CheckProtocol);
            this.SetParamSimple(map, prefix + "CheckInterval", this.CheckInterval);
            this.SetParamSimple(map, prefix + "PingNum", this.PingNum);
            this.SetParamSimple(map, prefix + "TcpPort", this.TcpPort);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "ReturnCodeThreshold", this.ReturnCodeThreshold);
            this.SetParamSimple(map, prefix + "EnableRedirect", this.EnableRedirect);
            this.SetParamSimple(map, prefix + "EnableSni", this.EnableSni);
            this.SetParamSimple(map, prefix + "PacketLossRate", this.PacketLossRate);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "FailTimes", this.FailTimes);
            this.SetParamSimple(map, prefix + "FailRate", this.FailRate);
            this.SetParamSimple(map, prefix + "CreatedOn", this.CreatedOn);
            this.SetParamSimple(map, prefix + "UpdatedOn", this.UpdatedOn);
            this.SetParamSimple(map, prefix + "DetectorStyle", this.DetectorStyle);
            this.SetParamSimple(map, prefix + "DetectNum", this.DetectNum);
            this.SetParamSimple(map, prefix + "ContinuePeriod", this.ContinuePeriod);
        }
    }
}

