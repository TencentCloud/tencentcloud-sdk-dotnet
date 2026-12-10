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

namespace TencentCloud.Pts.V20210728.Models
{
    using System.Collections.Generic;

    public class CreateFileRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 文件 ID。其值应为前序步骤上传该文件到 cos 桶后，文件在 cos 桶中的相应目录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// 项目 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// 文件种类，参数文件-1，协议文件-2，请求文件-3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Kind")]
        public long? Kind{ get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 文件大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public long? Size{ get; set; }

        /// <summary>
        /// 文件类型，文件夹-folder
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 行数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LineCount")]
        public long? LineCount{ get; set; }

        /// <summary>
        /// 前几行数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadLines")]
        public string[] HeadLines{ get; set; }

        /// <summary>
        /// 后几行数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TailLines")]
        public string[] TailLines{ get; set; }

        /// <summary>
        /// 表头是否在文件内
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeaderInFile")]
        public bool? HeaderInFile{ get; set; }

        /// <summary>
        /// 表头
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeaderColumns")]
        public string[] HeaderColumns{ get; set; }

        /// <summary>
        /// 文件夹中的文件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileInfos")]
        public FileInfo[] FileInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Kind", this.Kind);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "LineCount", this.LineCount);
            this.SetParamArraySimple(map, prefix + "HeadLines.", this.HeadLines);
            this.SetParamArraySimple(map, prefix + "TailLines.", this.TailLines);
            this.SetParamSimple(map, prefix + "HeaderInFile", this.HeaderInFile);
            this.SetParamArraySimple(map, prefix + "HeaderColumns.", this.HeaderColumns);
            this.SetParamArrayObj(map, prefix + "FileInfos.", this.FileInfos);
        }
    }
}

