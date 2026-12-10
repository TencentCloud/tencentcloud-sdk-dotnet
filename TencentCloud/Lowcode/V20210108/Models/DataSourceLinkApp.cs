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

namespace TencentCloud.Lowcode.V20210108.Models
{
    using System.Collections.Generic;

    public class DataSourceLinkApp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// 是否编辑状态使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EditStatusUse")]
        public long? EditStatusUse{ get; set; }

        /// <summary>
        /// 是否预览状态使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewStatusUse")]
        public long? PreviewStatusUse{ get; set; }

        /// <summary>
        /// 是否正式状态使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlineStatusUse")]
        public long? OnlineStatusUse{ get; set; }

        /// <summary>
        /// 数据源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSourceId")]
        public string DataSourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamSimple(map, prefix + "EditStatusUse", this.EditStatusUse);
            this.SetParamSimple(map, prefix + "PreviewStatusUse", this.PreviewStatusUse);
            this.SetParamSimple(map, prefix + "OnlineStatusUse", this.OnlineStatusUse);
            this.SetParamSimple(map, prefix + "DataSourceId", this.DataSourceId);
        }
    }
}

