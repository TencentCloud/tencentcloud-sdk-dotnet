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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class LogAnalysisSplunkConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网络类型：1内网，2公网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkType")]
        public long? NetworkType{ get; set; }

        /// <summary>
        /// <p>服务类型：1clb，2cvm，3云联网，4专线网关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public long? ServiceType{ get; set; }

        /// <summary>
        /// <p>目的账号侧HEC的clbVip或外网HEC IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HECIp")]
        public string HECIp{ get; set; }

        /// <summary>
        /// <p>目的账号侧HEC端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HECPort")]
        public long? HECPort{ get; set; }

        /// <summary>
        /// <p>HEC Token</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HECToken")]
        public string HECToken{ get; set; }

        /// <summary>
        /// <p>自定义 URI</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomUri")]
        public string CustomUri{ get; set; }

        /// <summary>
        /// <p>来源类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// <p>索引名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexName")]
        public string IndexName{ get; set; }

        /// <summary>
        /// <p>目的账号 UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SPLUNKUin")]
        public string SPLUNKUin{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Az")]
        public string Az{ get; set; }

        /// <summary>
        /// <p>所属网络</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>投递状态，1：健康，2：告警，3：异常</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public long? InstanceStatus{ get; set; }

        /// <summary>
        /// <p>认证方式：0空，1ssl</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public long? AuthType{ get; set; }

        /// <summary>
        /// <p>是否启用索引器：0/1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableIndexer")]
        public long? EnableIndexer{ get; set; }

        /// <summary>
        /// <p>数据来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NetworkType", this.NetworkType);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "HECIp", this.HECIp);
            this.SetParamSimple(map, prefix + "HECPort", this.HECPort);
            this.SetParamSimple(map, prefix + "HECToken", this.HECToken);
            this.SetParamSimple(map, prefix + "CustomUri", this.CustomUri);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "IndexName", this.IndexName);
            this.SetParamSimple(map, prefix + "SPLUNKUin", this.SPLUNKUin);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Az", this.Az);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamSimple(map, prefix + "EnableIndexer", this.EnableIndexer);
            this.SetParamSimple(map, prefix + "Source", this.Source);
        }
    }
}

