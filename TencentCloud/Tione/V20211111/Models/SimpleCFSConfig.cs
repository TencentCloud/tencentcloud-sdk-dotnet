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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class SimpleCFSConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>cfs的实例的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>存储的路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>评测集类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>评测集名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>本评测集使用时的推理参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferParam")]
        public string InferParam{ get; set; }

        /// <summary>
        /// <p>裁判模型打分代码环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JudgingFrameworkEnvs")]
        public EvaluationFrameworkEnv[] JudgingFrameworkEnvs{ get; set; }

        /// <summary>
        /// <p>数据集-指标配置的ID（非内置评测集必传）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasetMetricsId")]
        public string DatasetMetricsId{ get; set; }

        /// <summary>
        /// <p>本数据集已配置的指标的指标名：后端返回用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricNames")]
        public string[] MetricNames{ get; set; }

        /// <summary>
        /// <p>COS物料</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosPathInfo")]
        public CosPathInfo CosPathInfo{ get; set; }

        /// <summary>
        /// <p>评测集包含推理结果的模型名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferredForModels")]
        public string[] InferredForModels{ get; set; }

        /// <summary>
        /// <p>自定义评测任务配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomSpec")]
        public EvaluationCustomSpec CustomSpec{ get; set; }

        /// <summary>
        /// <p>待评测的文件名，为空默认为评测目录下所有文件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileRelativePaths")]
        public string[] FileRelativePaths{ get; set; }

        /// <summary>
        /// <p>GooseFS配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSSource")]
        public GooseFS GooseFSSource{ get; set; }

        /// <summary>
        /// GooseFSx 配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSx")]
        public GooseFSx GooseFSx{ get; set; }

        /// <summary>
        /// GooseFSx 客户端集群 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GooseFSxClientClusterId")]
        public string GooseFSxClientClusterId{ get; set; }

        /// <summary>
        /// CLS 日志数据拉取配置 【后端校验】Type = `CLS_LOG` 时必填；拉取结果保存到本 Input 的 CosPathInfo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogPullConfig")]
        public LogPullConfig LogPullConfig{ get; set; }

        /// <summary>
        /// CLS 日志数据拉取目标存储类型 【后端校验】Type = `CLS_LOG` 时必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogPullTargetStorageType")]
        public string LogPullTargetStorageType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "InferParam", this.InferParam);
            this.SetParamArrayObj(map, prefix + "JudgingFrameworkEnvs.", this.JudgingFrameworkEnvs);
            this.SetParamSimple(map, prefix + "DatasetMetricsId", this.DatasetMetricsId);
            this.SetParamArraySimple(map, prefix + "MetricNames.", this.MetricNames);
            this.SetParamObj(map, prefix + "CosPathInfo.", this.CosPathInfo);
            this.SetParamArraySimple(map, prefix + "InferredForModels.", this.InferredForModels);
            this.SetParamObj(map, prefix + "CustomSpec.", this.CustomSpec);
            this.SetParamArraySimple(map, prefix + "FileRelativePaths.", this.FileRelativePaths);
            this.SetParamObj(map, prefix + "GooseFSSource.", this.GooseFSSource);
            this.SetParamObj(map, prefix + "GooseFSx.", this.GooseFSx);
            this.SetParamSimple(map, prefix + "GooseFSxClientClusterId", this.GooseFSxClientClusterId);
            this.SetParamObj(map, prefix + "LogPullConfig.", this.LogPullConfig);
            this.SetParamSimple(map, prefix + "LogPullTargetStorageType", this.LogPullTargetStorageType);
        }
    }
}

