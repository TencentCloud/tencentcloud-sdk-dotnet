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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class RecycleFileReq : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemId")]
        public string ItemId{ get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemName")]
        public string ItemName{ get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemType")]
        public string ItemType{ get; set; }

        /// <summary>
        /// 业务来源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// 工作空间id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodeStudioWorkspaceId")]
        public string CodeStudioWorkspaceId{ get; set; }

        /// <summary>
        /// 权限范围
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessScope")]
        public string AccessScope{ get; set; }

        /// <summary>
        /// 父目录ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentFolderId")]
        public string ParentFolderId{ get; set; }

        /// <summary>
        /// 回收站中的路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrashPath")]
        public string TrashPath{ get; set; }

        /// <summary>
        /// 恢复：目标文件夹来源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetSourceType")]
        public string TargetSourceType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ItemId", this.ItemId);
            this.SetParamSimple(map, prefix + "ItemName", this.ItemName);
            this.SetParamSimple(map, prefix + "ItemType", this.ItemType);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "CodeStudioWorkspaceId", this.CodeStudioWorkspaceId);
            this.SetParamSimple(map, prefix + "AccessScope", this.AccessScope);
            this.SetParamSimple(map, prefix + "ParentFolderId", this.ParentFolderId);
            this.SetParamSimple(map, prefix + "TrashPath", this.TrashPath);
            this.SetParamSimple(map, prefix + "TargetSourceType", this.TargetSourceType);
        }
    }
}

