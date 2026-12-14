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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class SearchSessionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>内部Ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// <p>外部Ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// <p>用户名，长度不超过20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>账号，长度不超过64</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Account")]
        public string Account{ get; set; }

        /// <summary>
        /// <p>来源Ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FromIp")]
        public string FromIp{ get; set; }

        /// <summary>
        /// <p>搜索区间的开始时间。若入参是Id，则非必传，否则为必传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>搜索区间的结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>会话协议类型，只能是1、2、3或4 对应关系为1-tui 2-gui 3-file 4-数据库。若入参是Id，则非必传，否则为必传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kind")]
        public ulong? Kind{ get; set; }

        /// <summary>
        /// <p>偏移量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>分页的页内记录数，默认为20，最大200</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>姓名，长度不超过20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealName")]
        public string RealName{ get; set; }

        /// <summary>
        /// <p>主机名，长度不超过64</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// <p>状态，1为活跃，2为结束，3为强制离线，4为其他错误，5暂停会话</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>状态，1为活跃，2为结束，3为强制离线</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusSet")]
        public ulong?[] StatusSet{ get; set; }

        /// <summary>
        /// <p>会话Id</p><p>若该字段有设置值，则其他入参字段不作为搜索依据，仅按照入参Id作为过滤条件搜索会话</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>应用资产类型, 1-web</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppAssetKindSet")]
        public ulong?[] AppAssetKindSet{ get; set; }

        /// <summary>
        /// <p>应用资产Url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppAssetUrl")]
        public string AppAssetUrl{ get; set; }

        /// <summary>
        /// <p>资产类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceKind")]
        public string DeviceKind{ get; set; }

        /// <summary>
        /// <p>资产类型 Linux, EKS,TKE</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceKindSet")]
        public string[] DeviceKindSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Account", this.Account);
            this.SetParamSimple(map, prefix + "FromIp", this.FromIp);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Kind", this.Kind);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "RealName", this.RealName);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "StatusSet.", this.StatusSet);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamArraySimple(map, prefix + "AppAssetKindSet.", this.AppAssetKindSet);
            this.SetParamSimple(map, prefix + "AppAssetUrl", this.AppAssetUrl);
            this.SetParamSimple(map, prefix + "DeviceKind", this.DeviceKind);
            this.SetParamArraySimple(map, prefix + "DeviceKindSet.", this.DeviceKindSet);
        }
    }
}

