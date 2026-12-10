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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class BruteAttackInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>唯一Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>主机安全客户端唯一标识UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// <p>主机ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineIp")]
        public string MachineIp{ get; set; }

        /// <summary>
        /// <p>主机名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineName")]
        public string MachineName{ get; set; }

        /// <summary>
        /// <p>用户名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>来源ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcIp")]
        public string SrcIp{ get; set; }

        /// <summary>
        /// <p>SUCCESS：破解成功；FAILED：破解失败</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>国家id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Country")]
        public ulong? Country{ get; set; }

        /// <summary>
        /// <p>城市id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public ulong? City{ get; set; }

        /// <summary>
        /// <p>省份id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Province")]
        public ulong? Province{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>0 -未阻断(客户端版本过低或阻断尝试下发中（10秒内会更新阻断状态）。)<br>1 -阻断(本次已完成。)<br>2 -阻断失败(服务暂不可用，本次未成功阻断。)<br>3 -不阻断(来源 IP 为内网 IP，为降低误拦本次未阻断。)<br>4 -不阻断(可用区不支持阻断)<br>10-阻断中<br>81-不阻断(未开启自动阻断。)<br>82-不阻断(主机防护版本不支持阻断。)<br>83-不阻断(来源 IP 命中用户白名单。)<br>86-不阻断(来源 IP 命中智能过白（威胁情报白名单），为降低误拦本次未阻断。)<br>87-不阻断(客户端离线，无法下发阻断。)<br>88-不阻断(来源 IP 命中智能过白（归属于本账号下的公网IP），为降低误拦本次未阻断。)<br>89-不阻断(来源 IP 为 IPv6，暂不支持阻断。)<br>90-不阻断(来源 IP 命中智能过白（影响客户广度较低），为降低误拦本次未阻断。)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanStatus")]
        public ulong? BanStatus{ get; set; }

        /// <summary>
        /// <p>事件类型：200-暴力破解事件，300-暴力破解成功事件（页面展示），400-暴力破解不存在的账号事件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventType")]
        public ulong? EventType{ get; set; }

        /// <summary>
        /// <p>发生次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// <p>机器UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// <p>是否为专业版（true/false）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsProVersion")]
        public bool? IsProVersion{ get; set; }

        /// <summary>
        /// <p>被攻击的服务的用户名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public ulong? Port{ get; set; }

        /// <summary>
        /// <p>最近攻击时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>0：待处理，1：忽略，5：已处理，6：加入白名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataStatus")]
        public ulong? DataStatus{ get; set; }

        /// <summary>
        /// <p>附加信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineExtraInfo")]
        public MachineExtraInfo MachineExtraInfo{ get; set; }

        /// <summary>
        /// <p>地理位置中文名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// <p>威胁等级：0低危，1中危，2高危</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public ulong? RiskLevel{ get; set; }

        /// <summary>
        /// <p>事件来源：0--阻断规则，1--威胁情报</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFrom")]
        public long? DataFrom{ get; set; }

        /// <summary>
        /// <p>破解状态说明</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackStatusDesc")]
        public string AttackStatusDesc{ get; set; }

        /// <summary>
        /// <p>阻断过期时间（仅阻断中事件有效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanExpiredTime")]
        public string BanExpiredTime{ get; set; }

        /// <summary>
        /// <p>IP分析</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPAnalyse")]
        public IPAnalyse IPAnalyse{ get; set; }

        /// <summary>
        /// <p>机器类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineType")]
        public string MachineType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "MachineIp", this.MachineIp);
            this.SetParamSimple(map, prefix + "MachineName", this.MachineName);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "SrcIp", this.SrcIp);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Country", this.Country);
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamSimple(map, prefix + "Province", this.Province);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "BanStatus", this.BanStatus);
            this.SetParamSimple(map, prefix + "EventType", this.EventType);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "IsProVersion", this.IsProVersion);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "DataStatus", this.DataStatus);
            this.SetParamObj(map, prefix + "MachineExtraInfo.", this.MachineExtraInfo);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "DataFrom", this.DataFrom);
            this.SetParamSimple(map, prefix + "AttackStatusDesc", this.AttackStatusDesc);
            this.SetParamSimple(map, prefix + "BanExpiredTime", this.BanExpiredTime);
            this.SetParamObj(map, prefix + "IPAnalyse.", this.IPAnalyse);
            this.SetParamSimple(map, prefix + "MachineType", this.MachineType);
        }
    }
}

