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

namespace TencentCloud.Iss.V20230517.Models
{
    using System.Collections.Generic;

    public class ListOrganizationChannelsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 组织ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationId")]
        public string OrganizationId{ get; set; }

        /// <summary>
        /// 每页最大数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 第几页 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// 查询条件，则按照设备名称查询
        /// 查询条件同时只有一个生效。长度不超过32字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 查询条件，则按照通道名称查询
        /// 查询条件同时只有一个生效。长度不超过32字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelName")]
        public string ChannelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OrganizationId", this.OrganizationId);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "ChannelName", this.ChannelName);
        }
    }
}

