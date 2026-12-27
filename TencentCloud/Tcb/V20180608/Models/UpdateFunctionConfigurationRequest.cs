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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class UpdateFunctionConfigurationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>环境ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// <p>要修改的函数名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionName")]
        public string FunctionName{ get; set; }

        /// <summary>
        /// <p>函数描述。最大支持 1000 个英文字母、数字、空格、逗号和英文句号，支持中文</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>函数运行时内存大小，默认为 128 M，可选范围64M、128 M-3072 M，以 128MB 为阶梯。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemorySize")]
        public long? MemorySize{ get; set; }

        /// <summary>
        /// <p>函数最长执行时间，单位为秒，可选值范围 1-900 秒，默认为 3 秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// <p>函数的环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Environment")]
        public FunctionEnvironment Environment{ get; set; }

        /// <summary>
        /// <p>函数的私有网络配置</p><p>云函数绑定 VPC 会消耗 HAVIP，每个私有网络、子网与安全组组合消耗 1 个 HAVIP，每个账号默认允许创建 10 个 HAVIP，即可绑定 10 个 VPC。详见 <a href="https://cloud.tencent.com/document/product/215/36691">HAVIP 概述</a> 与 <a href="https://cloud.tencent.com/document/product/215/36692">HAVIP 限制说明</a>。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcConfig")]
        public FunctionVpcConfig VpcConfig{ get; set; }

        /// <summary>
        /// <p>公网访问配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicNetConfig")]
        public FunctionPublicNetConfig PublicNetConfig{ get; set; }

        /// <summary>
        /// <p>单实例多并发配置。只支持Web函数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceConcurrencyConfig")]
        public InstanceConcurrencyConfig InstanceConcurrencyConfig{ get; set; }

        /// <summary>
        /// <p>函数运行环境，创建时指定，目前不支持修改。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Runtime")]
        public string Runtime{ get; set; }

        /// <summary>
        /// <p>函数绑定的角色</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// <p>在线依赖安装，TRUE 表示安装，仅支持 Node.js 函数。 </p><p>默认值：FALSE</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstallDependency")]
        public string InstallDependency{ get; set; }

        /// <summary>
        /// <p>日志投递到的cls Topic ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsTopicId")]
        public string ClsTopicId{ get; set; }

        /// <summary>
        /// <p>日志投递到的cls日志集ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsLogsetId")]
        public string ClsLogsetId{ get; set; }

        /// <summary>
        /// <p>在更新时是否同步发布新版本</p><p>默认值：FALSE</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Publish")]
        public string Publish{ get; set; }

        /// <summary>
        /// <p>是否开启L5访问能力，TRUE 为开启，FALSE为关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("L5Enable")]
        public string L5Enable{ get; set; }

        /// <summary>
        /// <p>函数要关联的层版本列表，层的版本会按照在列表中顺序依次覆盖。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Layers")]
        public FunctionLayer[] Layers{ get; set; }

        /// <summary>
        /// <p>函数关联的死信队列信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadLetterConfig")]
        public DeadLetterConfig DeadLetterConfig{ get; set; }

        /// <summary>
        /// <p>文件系统配置入参，用于云函数绑定CFS文件系统</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CfsConfig")]
        public CfsConfig CfsConfig{ get; set; }

        /// <summary>
        /// <p>函数初始化执行超时时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitTimeout")]
        public long? InitTimeout{ get; set; }

        /// <summary>
        /// <p>HTTP函数配置ProtocolType访问协议，当前协议可配置的参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolParams")]
        public ProtocolParams ProtocolParams{ get; set; }

        /// <summary>
        /// <p>是否开启Dns缓存能力。只支持EVENT函数。</p><p>默认值：FALSE</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DnsCache")]
        public string DnsCache{ get; set; }

        /// <summary>
        /// <p>内网访问配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetConfig")]
        public IntranetConfigIn IntranetConfig{ get; set; }

        /// <summary>
        /// <p>忽略系统日志上报</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IgnoreSysLog")]
        public string IgnoreSysLog{ get; set; }

        /// <summary>
        /// <p>session源配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionSourceConfig")]
        public SessionSourceInfo[] SessionSourceConfig{ get; set; }

        /// <summary>
        /// <p>请求类型</p><p>枚举值：</p><ul><li>Session-Based： 基于会话</li><li>Request-Based： 基于请求</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestType")]
        public string RequestType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamSimple(map, prefix + "FunctionName", this.FunctionName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "MemorySize", this.MemorySize);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamObj(map, prefix + "Environment.", this.Environment);
            this.SetParamObj(map, prefix + "VpcConfig.", this.VpcConfig);
            this.SetParamObj(map, prefix + "PublicNetConfig.", this.PublicNetConfig);
            this.SetParamObj(map, prefix + "InstanceConcurrencyConfig.", this.InstanceConcurrencyConfig);
            this.SetParamSimple(map, prefix + "Runtime", this.Runtime);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "InstallDependency", this.InstallDependency);
            this.SetParamSimple(map, prefix + "ClsTopicId", this.ClsTopicId);
            this.SetParamSimple(map, prefix + "ClsLogsetId", this.ClsLogsetId);
            this.SetParamSimple(map, prefix + "Publish", this.Publish);
            this.SetParamSimple(map, prefix + "L5Enable", this.L5Enable);
            this.SetParamArrayObj(map, prefix + "Layers.", this.Layers);
            this.SetParamObj(map, prefix + "DeadLetterConfig.", this.DeadLetterConfig);
            this.SetParamObj(map, prefix + "CfsConfig.", this.CfsConfig);
            this.SetParamSimple(map, prefix + "InitTimeout", this.InitTimeout);
            this.SetParamObj(map, prefix + "ProtocolParams.", this.ProtocolParams);
            this.SetParamSimple(map, prefix + "DnsCache", this.DnsCache);
            this.SetParamObj(map, prefix + "IntranetConfig.", this.IntranetConfig);
            this.SetParamSimple(map, prefix + "IgnoreSysLog", this.IgnoreSysLog);
            this.SetParamArrayObj(map, prefix + "SessionSourceConfig.", this.SessionSourceConfig);
            this.SetParamSimple(map, prefix + "RequestType", this.RequestType);
        }
    }
}

