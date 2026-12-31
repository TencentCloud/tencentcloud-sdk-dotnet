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

namespace TencentCloud.Tem.V20210701.Models
{
    using System.Collections.Generic;

    public class NodeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// node名字
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// node可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 节点子网 ID，可在私有网络控制台子网页查看，或通过查询子网列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 可用IP数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableIpCount")]
        public string AvailableIpCount{ get; set; }

        /// <summary>
        /// cidr块
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cidr")]
        public string Cidr{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "AvailableIpCount", this.AvailableIpCount);
            this.SetParamSimple(map, prefix + "Cidr", this.Cidr);
        }
    }
}

