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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ServiceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceID")]
        public string ServiceID{ get; set; }

        /// <summary>
        /// 主机id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostID")]
        public string HostID{ get; set; }

        /// <summary>
        /// 主机ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostIP")]
        public string HostIP{ get; set; }

        /// <summary>
        /// 容器名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerName")]
        public string ContainerName{ get; set; }

        /// <summary>
        /// 服务名 例如nginx/redis
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunAs")]
        public string RunAs{ get; set; }

        /// <summary>
        /// 监听端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Listen")]
        public string[] Listen{ get; set; }

        /// <summary>
        /// 配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public string Config{ get; set; }

        /// <summary>
        /// 关联进程数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessCnt")]
        public ulong? ProcessCnt{ get; set; }

        /// <summary>
        /// 访问日志
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessLog")]
        public string AccessLog{ get; set; }

        /// <summary>
        /// 错误日志
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorLog")]
        public string ErrorLog{ get; set; }

        /// <summary>
        /// 数据目录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataPath")]
        public string DataPath{ get; set; }

        /// <summary>
        /// web目录
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebRoot")]
        public string WebRoot{ get; set; }

        /// <summary>
        /// 关联的进程id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pids")]
        public ulong?[] Pids{ get; set; }

        /// <summary>
        /// 服务类型 app,web,db
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainType")]
        public string MainType{ get; set; }

        /// <summary>
        /// 执行文件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Exe")]
        public string Exe{ get; set; }

        /// <summary>
        /// 服务命令行参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameter")]
        public string Parameter{ get; set; }

        /// <summary>
        /// 容器id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerId")]
        public string ContainerId{ get; set; }

        /// <summary>
        /// 主机名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostName")]
        public string HostName{ get; set; }

        /// <summary>
        /// 外网ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// 节点id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeID")]
        public string NodeID{ get; set; }

        /// <summary>
        /// podip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodIP")]
        public string PodIP{ get; set; }

        /// <summary>
        /// pod名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// 节点类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// 超级节点唯一id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeUniqueID")]
        public string NodeUniqueID{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceID", this.ServiceID);
            this.SetParamSimple(map, prefix + "HostID", this.HostID);
            this.SetParamSimple(map, prefix + "HostIP", this.HostIP);
            this.SetParamSimple(map, prefix + "ContainerName", this.ContainerName);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "RunAs", this.RunAs);
            this.SetParamArraySimple(map, prefix + "Listen.", this.Listen);
            this.SetParamSimple(map, prefix + "Config", this.Config);
            this.SetParamSimple(map, prefix + "ProcessCnt", this.ProcessCnt);
            this.SetParamSimple(map, prefix + "AccessLog", this.AccessLog);
            this.SetParamSimple(map, prefix + "ErrorLog", this.ErrorLog);
            this.SetParamSimple(map, prefix + "DataPath", this.DataPath);
            this.SetParamSimple(map, prefix + "WebRoot", this.WebRoot);
            this.SetParamArraySimple(map, prefix + "Pids.", this.Pids);
            this.SetParamSimple(map, prefix + "MainType", this.MainType);
            this.SetParamSimple(map, prefix + "Exe", this.Exe);
            this.SetParamSimple(map, prefix + "Parameter", this.Parameter);
            this.SetParamSimple(map, prefix + "ContainerId", this.ContainerId);
            this.SetParamSimple(map, prefix + "HostName", this.HostName);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "NodeID", this.NodeID);
            this.SetParamSimple(map, prefix + "PodIP", this.PodIP);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "NodeUniqueID", this.NodeUniqueID);
        }
    }
}

