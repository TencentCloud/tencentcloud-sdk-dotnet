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

namespace TencentCloud.Omics.V20221128.Models
{
    using System.Collections.Generic;

    public class RunMetadata : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunType")]
        public string RunType{ get; set; }

        /// <summary>
        /// 任务ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunId")]
        public string RunId{ get; set; }

        /// <summary>
        /// 父层ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParentId")]
        public string ParentId{ get; set; }

        /// <summary>
        /// 作业ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// 作业名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallName")]
        public string CallName{ get; set; }

        /// <summary>
        /// Scatter索引。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScatterIndex")]
        public string ScatterIndex{ get; set; }

        /// <summary>
        /// 输入。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Input")]
        public string Input{ get; set; }

        /// <summary>
        /// 输出。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Output")]
        public string Output{ get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 错误信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// 提交时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubmitTime")]
        public string SubmitTime{ get; set; }

        /// <summary>
        /// 结束时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// 命令行。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Command")]
        public string Command{ get; set; }

        /// <summary>
        /// 运行时。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Runtime")]
        public string Runtime{ get; set; }

        /// <summary>
        /// 预处理。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Preprocess")]
        public bool? Preprocess{ get; set; }

        /// <summary>
        /// 后处理。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostProcess")]
        public bool? PostProcess{ get; set; }

        /// <summary>
        /// Cache命中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallCached")]
        public bool? CallCached{ get; set; }

        /// <summary>
        /// 工作目录。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkDir")]
        public string WorkDir{ get; set; }

        /// <summary>
        /// 标准输出。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stdout")]
        public string Stdout{ get; set; }

        /// <summary>
        /// 错误输出。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stderr")]
        public string Stderr{ get; set; }

        /// <summary>
        /// 其他信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Meta")]
        public string Meta{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RunType", this.RunType);
            this.SetParamSimple(map, prefix + "RunId", this.RunId);
            this.SetParamSimple(map, prefix + "ParentId", this.ParentId);
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "CallName", this.CallName);
            this.SetParamSimple(map, prefix + "ScatterIndex", this.ScatterIndex);
            this.SetParamSimple(map, prefix + "Input", this.Input);
            this.SetParamSimple(map, prefix + "Output", this.Output);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "SubmitTime", this.SubmitTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Command", this.Command);
            this.SetParamSimple(map, prefix + "Runtime", this.Runtime);
            this.SetParamSimple(map, prefix + "Preprocess", this.Preprocess);
            this.SetParamSimple(map, prefix + "PostProcess", this.PostProcess);
            this.SetParamSimple(map, prefix + "CallCached", this.CallCached);
            this.SetParamSimple(map, prefix + "WorkDir", this.WorkDir);
            this.SetParamSimple(map, prefix + "Stdout", this.Stdout);
            this.SetParamSimple(map, prefix + "Stderr", this.Stderr);
            this.SetParamSimple(map, prefix + "Meta", this.Meta);
        }
    }
}

