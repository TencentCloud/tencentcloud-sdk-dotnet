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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class DescribeGatewayApisRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>分组ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>翻页偏移量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>每页的记录数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>搜索关键字，支持 API path</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchWord")]
        public string SearchWord{ get; set; }

        /// <summary>
        /// <p>部署组ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayDeployGroupId")]
        public string GatewayDeployGroupId{ get; set; }

        /// <summary>
        /// <p>发布状态, drafted(未发布)/released(已发布)/releasing(发布中)/failed(发布失败)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReleaseStatus")]
        public string ReleaseStatus{ get; set; }

        /// <summary>
        /// <p>返回扩展出参字段名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendFieldList")]
        public string[] ExtendFieldList{ get; set; }

        /// <summary>
        /// <p>服务接口状态</p><p>枚举值：</p><ul><li>ONLINE： 在线状态</li><li>OFFLINE： 离线状态</li><li>UNKNOWN： 未知</li><li>DELETED： 查询MS API不存在</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiOnlineStatus")]
        public string ApiOnlineStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "SearchWord", this.SearchWord);
            this.SetParamSimple(map, prefix + "GatewayDeployGroupId", this.GatewayDeployGroupId);
            this.SetParamSimple(map, prefix + "ReleaseStatus", this.ReleaseStatus);
            this.SetParamArraySimple(map, prefix + "ExtendFieldList.", this.ExtendFieldList);
            this.SetParamSimple(map, prefix + "ApiOnlineStatus", this.ApiOnlineStatus);
        }
    }
}

