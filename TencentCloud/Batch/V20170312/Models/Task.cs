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

namespace TencentCloud.Batch.V20170312.Models
{
    using System.Collections.Generic;

    public class Task : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用程序信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Application")]
        public Application Application{ get; set; }

        /// <summary>
        /// 任务名称，在一个作业内部唯一
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// 任务实例运行个数，默认为1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskInstanceNum")]
        public ulong? TaskInstanceNum{ get; set; }

        /// <summary>
        /// 运行环境信息，ComputeEnv 和 EnvId 必须指定一个（且只有一个）参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeEnv")]
        public AnonymousComputeEnv ComputeEnv{ get; set; }

        /// <summary>
        /// 计算环境ID，ComputeEnv 和 EnvId 必须指定一个（且只有一个）参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// 重定向信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedirectInfo")]
        public RedirectInfo RedirectInfo{ get; set; }

        /// <summary>
        /// 重定向本地信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedirectLocalInfo")]
        public RedirectLocalInfo RedirectLocalInfo{ get; set; }

        /// <summary>
        /// 输入映射
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputMappings")]
        public InputMapping[] InputMappings{ get; set; }

        /// <summary>
        /// 输出映射
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputMappings")]
        public OutputMapping[] OutputMappings{ get; set; }

        /// <summary>
        /// 输出映射配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputMappingConfigs")]
        public OutputMappingConfig[] OutputMappingConfigs{ get; set; }

        /// <summary>
        /// 自定义环境变量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvVars")]
        public EnvVar[] EnvVars{ get; set; }

        /// <summary>
        /// 授权信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Authentications")]
        public Authentication[] Authentications{ get; set; }

        /// <summary>
        /// TaskInstance失败后处理方式，取值包括
        /// 
        /// - TERMINATE：销毁计算实例（默认）、
        /// - INTERRUPT：中断任务，保留计算实例、
        /// - FAST_INTERRUPT： 快速中断任务， 保留计算实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedAction")]
        public string FailedAction{ get; set; }

        /// <summary>
        /// 任务失败后的最大重试次数，默认为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRetryCount")]
        public ulong? MaxRetryCount{ get; set; }

        /// <summary>
        /// 任务启动后的超时时间，单位秒，默认为86400秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// 任务最大并发数限制，默认没有限制。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrentNum")]
        public ulong? MaxConcurrentNum{ get; set; }

        /// <summary>
        /// 任务完成后，重启计算节点。适用于指定计算环境执行任务。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartComputeNode")]
        public bool? RestartComputeNode{ get; set; }

        /// <summary>
        /// 启动任务过程中，创建计算资源如CVM失败后的最大重试次数，默认为0。最大值100。
        /// 计算资源创建重试的等待时间间隔策略设置如下：
        /// [1, 3]: 等待600 s发起重试；
        /// [4, 10]: 等待900 s发起重试；
        /// [11, 50]: 等待1800 s发起重试；
        /// [51, 100]: 等待3600 s发起重试；
        /// [a, b]表示重试次数区间，每次重试的等待时间随着重试次数的增加而递增。
        /// 例如，计算资源创建重试8次的耗时为：3*600 + 5*900 = 6300 s
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceMaxRetryCount")]
        public ulong? ResourceMaxRetryCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Application.", this.Application);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "TaskInstanceNum", this.TaskInstanceNum);
            this.SetParamObj(map, prefix + "ComputeEnv.", this.ComputeEnv);
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamObj(map, prefix + "RedirectInfo.", this.RedirectInfo);
            this.SetParamObj(map, prefix + "RedirectLocalInfo.", this.RedirectLocalInfo);
            this.SetParamArrayObj(map, prefix + "InputMappings.", this.InputMappings);
            this.SetParamArrayObj(map, prefix + "OutputMappings.", this.OutputMappings);
            this.SetParamArrayObj(map, prefix + "OutputMappingConfigs.", this.OutputMappingConfigs);
            this.SetParamArrayObj(map, prefix + "EnvVars.", this.EnvVars);
            this.SetParamArrayObj(map, prefix + "Authentications.", this.Authentications);
            this.SetParamSimple(map, prefix + "FailedAction", this.FailedAction);
            this.SetParamSimple(map, prefix + "MaxRetryCount", this.MaxRetryCount);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "MaxConcurrentNum", this.MaxConcurrentNum);
            this.SetParamSimple(map, prefix + "RestartComputeNode", this.RestartComputeNode);
            this.SetParamSimple(map, prefix + "ResourceMaxRetryCount", this.ResourceMaxRetryCount);
        }
    }
}

