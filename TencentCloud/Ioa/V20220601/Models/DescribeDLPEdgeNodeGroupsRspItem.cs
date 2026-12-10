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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class DescribeDLPEdgeNodeGroupsRspItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自增id，数据库中唯一</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>节点分组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>节点分组id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>包含边缘节点数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeCount")]
        public long? EdgeCount{ get; set; }

        /// <summary>
        /// <p>分组中英文</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupNameI18n")]
        public I18nString[] GroupNameI18n{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "EdgeCount", this.EdgeCount);
            this.SetParamArrayObj(map, prefix + "GroupNameI18n.", this.GroupNameI18n);
        }
    }
}

