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

namespace TencentCloud.Tcaplusdb.V20190823.Models
{
    using System.Collections.Generic;

    public class VerifyIdlFilesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 待创建表格的集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 待创建表格的表格组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableGroupId")]
        public string TableGroupId{ get; set; }

        /// <summary>
        /// 曾经上传过的IDL文件信息列表，与NewIdlFiles至少有一者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExistingIdlFiles")]
        public IdlFileInfo[] ExistingIdlFiles{ get; set; }

        /// <summary>
        /// 待上传的IDL文件信息列表，与ExistingIdlFiles至少有一者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewIdlFiles")]
        public IdlFileInfo[] NewIdlFiles{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "TableGroupId", this.TableGroupId);
            this.SetParamArrayObj(map, prefix + "ExistingIdlFiles.", this.ExistingIdlFiles);
            this.SetParamArrayObj(map, prefix + "NewIdlFiles.", this.NewIdlFiles);
        }
    }
}

