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

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class ModifyFolderRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 只有移动文件夹的场景必填，如果是批量移动作业的场景，非必填。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceFolderId")]
        public string SourceFolderId{ get; set; }

        /// <summary>
        /// 如需拖拽文件夹，需传入目标文件夹ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetFolderId")]
        public string TargetFolderId{ get; set; }

        /// <summary>
        /// 如需修改文件夹名，需传入FolderName字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FolderName")]
        public string FolderName{ get; set; }

        /// <summary>
        /// 文件夹类型，0是任务文件夹，1是依赖文件夹
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FolderType")]
        public long? FolderType{ get; set; }

        /// <summary>
        /// 批量移动的作业serial id 列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceJobIds")]
        public string[] SourceJobIds{ get; set; }

        /// <summary>
        /// 工作空间 SerialId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceId")]
        public string WorkSpaceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceFolderId", this.SourceFolderId);
            this.SetParamSimple(map, prefix + "TargetFolderId", this.TargetFolderId);
            this.SetParamSimple(map, prefix + "FolderName", this.FolderName);
            this.SetParamSimple(map, prefix + "FolderType", this.FolderType);
            this.SetParamArraySimple(map, prefix + "SourceJobIds.", this.SourceJobIds);
            this.SetParamSimple(map, prefix + "WorkSpaceId", this.WorkSpaceId);
        }
    }
}

